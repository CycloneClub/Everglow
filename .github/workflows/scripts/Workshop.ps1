#Requires -Version 7.4
. "$PSScriptRoot/Release.ps1"

function Assert-WorkshopTarget([string]$AppId, [string]$WorkshopId, [string]$ModName, [string]$Environment) {
	if ($AppId -cne '1281930' -or $WorkshopId -notmatch '\A[1-9][0-9]{0,18}\z' -or
		$ModName -cnotmatch '\A[A-Za-z][A-Za-z0-9_]*\z') { throw 'Invalid Workshop target.' }
	switch -CaseSensitive ($Environment) {
		'steam-testing' {
			if ($WorkshopId -eq '2906178094' -or $ModName -eq 'Everglow') { throw 'Testing requires a separate item and mod name.' }
		}
		'steam-production' {
			if ($WorkshopId -ne '2906178094' -or $ModName -cne 'Everglow') { throw 'Wrong production item.' }
		}
		default { throw 'Unknown Steam environment.' }
	}
}

function Get-WorkshopFiles([string]$Directory, [string]$WorkshopId, [string]$ModName) {
	# Only admit known tML layout. Never recursively copy arbitrary files or follow links.
	$root = Get-Item -LiteralPath $Directory -Force
	if (!$root.PSIsContainer -or $root.Attributes.HasFlag([IO.FileAttributes]::ReparsePoint)) { throw 'Invalid Workshop root.' }
	$files = [ordered]@{}
	foreach ($entry in Get-ChildItem -LiteralPath $Directory -Force | Sort-Object Name) {
		if ($entry.Attributes.HasFlag([IO.FileAttributes]::ReparsePoint)) { throw 'Workshop links are forbidden.' }
		if (!$entry.PSIsContainer -and $entry.Name -ceq 'workshop.json') {
			$manifest = Get-Content -LiteralPath $entry.FullName -Raw | ConvertFrom-Json
			if ($manifest.ContentType -cne 'Mod' -or [string]$manifest.SteamEntryId -cne $WorkshopId -or
				[string]$manifest.WorkshopPublishedVersion -cne '1') { throw 'Unexpected workshop.json identity or schema.' }
			$files.Add('workshop.json', (Get-FileSha256 $entry.FullName))
			continue
		}
		if (!$entry.PSIsContainer -or $entry.Name -cnotmatch '\A[0-9]{4}\.(?:[1-9]|1[0-2])\z') {
			throw 'Unexpected file or folder in Workshop root.'
		}
		$children = @(Get-ChildItem -LiteralPath $entry.FullName -Force)
		if ($children.Count -ne 1 -or $children[0].PSIsContainer -or $children[0].Name -cne "$ModName.tmod" -or
			$children[0].Attributes.HasFlag([IO.FileAttributes]::ReparsePoint)) { throw 'Unexpected Workshop version folder contents.' }
		$files.Add("$($entry.Name)/$ModName.tmod", (Get-FileSha256 $children[0].FullName))
	}
	if (!$files.Contains('workshop.json') -or $files.Count -lt 2) { throw 'An existing Workshop item with at least one mod is required.' }
	$files
}

function Assert-WorkshopFiles([System.Collections.IDictionary]$Expected, [System.Collections.IDictionary]$Actual) {
	if ($Expected.Count -ne $Actual.Count) { throw 'Workshop file count changed.' }
	foreach ($path in $Expected.Keys) {
		if ($Expected[$path] -cne $Actual[$path]) { throw "Workshop file mismatch: $path" }
	}
}

function Get-WorkshopPlan([string]$Directory, $Files, $Mod, [string]$ModHash) {
	$target = "$($Mod.Channel)/$($Mod.Name).tmod"
	$previous = $null
	$identical = $Files[$target] -ceq $ModHash
	# tML WorkshopSocialModule.CalculateVersionsData compares Major.Minor, not full tML builds.
	foreach ($path in $Files.Keys) {
		if ($path -eq 'workshop.json') { continue }
		$old = Read-TModMetadata "$Directory/$path"
		if ($old.Name -cne $Mod.Name -or "$($old.Channel)/$($old.Name).tmod" -cne $path) { throw "Misplaced Workshop mod: $path" }
		if ($old.Channel -eq $Mod.Channel) {
			$previous = $old.Version.ToString()
			if ($identical) { continue }
		}
		if ($old.Channel -le $Mod.Channel -and $old.Version -ge $Mod.Version) { throw "Version must exceed $($old.Version) on $($old.Channel)." }
		if ($old.Channel -gt $Mod.Channel -and $old.Version -lt $Mod.Version) { throw "Version exceeds future release on $($old.Channel)." }
	}
	[pscustomobject]@{
		Target = $target
		Previous = $previous
		AlreadyPublished = $identical
	}
}

function Get-WorkshopDescriptionHash([string]$Description) {
	$text = $Description.TrimEnd() -replace '\r\n?', [char]10
	[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes($text)))
}

function ConvertTo-WorkshopVdf([System.Collections.IDictionary]$Fields) {
	$lines = @('"workshopitem"', '{')
	foreach ($key in $Fields.Keys) {
		$value = [string]$Fields[$key]
		if ($value -match '[\x00-\x08\x0B\x0C\x0E-\x1F\x7F]') { throw 'Control character in VDF.' }
		$value = ($value -replace '\r\n?', [char]10).Replace('\', '\\').Replace('"', '\"')
		$lines += '"{0}" "{1}"' -f $key, $value
	}
	($lines + '}') -join [char]10
}

function Test-WorkshopReadback($Package, [string]$Directory, [switch]$AllowOlder) {
	$actual = Get-WorkshopFiles $Directory $Package.WorkshopId $Package.ModName
	if ($AllowOlder -and $actual[$Package.Target] -cne $Package.Sha256) {
		# Only the target package can differ. Never accept a corrupt or divergent same-version build.
		$expected = [ordered]@{} + $Package.Files
		$expected.Remove($Package.Target)
		if ($actual.Contains($Package.Target)) {
			$old = Read-TModMetadata "$Directory/$($Package.Target)"
			if ("$($old.Channel)/$($old.Name).tmod" -cne $Package.Target -or
				$old.Version -ge [version]$Package.Version) { throw 'Unexpected public Workshop build.' }
			$actual.Remove($Package.Target)
		}
		Assert-WorkshopFiles $expected $actual
		return $false
	}
	Assert-WorkshopFiles $Package.Files $actual
	if ($actual[$Package.Target] -cne $Package.Sha256) { throw 'Readback hash mismatch.' }
	$mod = Read-TModMetadata "$Directory/$($Package.Target)"
	if ($mod.Version.ToString() -cne $Package.Version -or $mod.Name -cne $Package.ModName -or
		$mod.TmlVersion.ToString() -cne $Package.TmlVersion) { throw 'Readback identity mismatch.' }
	return $true
}

function Assert-WorkshopReadback($Package, [string]$Directory) {
	$null = Test-WorkshopReadback $Package $Directory
}
