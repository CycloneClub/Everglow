#Requires -Version 7.4
. "$PSScriptRoot/Release.ps1"

function Assert-WorkshopTarget([string]$AppId, [string]$WorkshopId, [string]$ModName, [string]$Environment) {
	if ($AppId -cne '1281930') { throw 'STEAM_APP_ID must be 1281930 for tModLoader.' }
	if ($WorkshopId -notmatch '\A[1-9][0-9]{0,18}\z') { throw 'STEAM_WORKSHOP_ID must contain 1 to 19 digits without leading zeros.' }
	if ($ModName -cnotmatch '\A[A-Za-z][A-Za-z0-9_]*\z') { throw 'Invalid mod name. Check STEAM_TEST_MOD for a leading letter followed by letters, digits or underscores.' }
	switch -CaseSensitive ($Environment) {
		'steam-testing' {
			if ($WorkshopId -eq '2906178094') { throw 'Testing requires a separate STEAM_WORKSHOP_ID.' }
			if ($ModName -eq 'Everglow') { throw 'Testing requires a STEAM_TEST_MOD other than Everglow.' }
		}
		'steam-production' {
			if ($WorkshopId -ne '2906178094') { throw 'Wrong production item. STEAM_WORKSHOP_ID must be 2906178094.' }
			if ($ModName -cne 'Everglow') { throw 'Production mod name must be Everglow.' }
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
			if ($manifest.ContentType -cne 'Mod') { throw 'workshop.json ContentType must be Mod.' }
			if ([string]$manifest.SteamEntryId -cne $WorkshopId) { throw "workshop.json SteamEntryId must match item $WorkshopId." }
			if ([string]$manifest.WorkshopPublishedVersion -cne '1') { throw 'workshop.json WorkshopPublishedVersion must be 1.' }
			$files.Add('workshop.json', (Get-FileSha256 $entry.FullName))
			continue
		}
		if (!$entry.PSIsContainer -or $entry.Name -cnotmatch '\A[0-9]{4}\.(?:[1-9]|1[0-2])\z') {
			throw 'Unexpected file or folder in Workshop root.'
		}
		$children = @(Get-ChildItem -LiteralPath $entry.FullName -Force)
		if ($children.Count -ne 1 -or $children[0].PSIsContainer -or $children[0].Name -cne "$ModName.tmod" -or
			$children[0].Attributes.HasFlag([IO.FileAttributes]::ReparsePoint)) { throw "Expected only $ModName.tmod in Workshop folder $($entry.Name)." }
		$files.Add("$($entry.Name)/$ModName.tmod", (Get-FileSha256 $children[0].FullName))
	}
	if (!$files.Contains('workshop.json')) { throw 'Workshop root is missing workshop.json.' }
	if ($files.Count -lt 2) { throw "Workshop item $WorkshopId has no tML version folder containing $ModName.tmod." }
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

function ConvertTo-WorkshopVdf([System.Collections.IDictionary]$Fields) {
	$lines = @('"workshopitem"', '{')
	foreach ($key in $Fields.Keys) {
		$value = [string]$Fields[$key]
		if ($value -match '[\x00-\x08\x0B\x0C\x0E-\x1F\x7F]') { throw "Control character in VDF field $key." }
		$value = ($value -replace '\r\n?', [char]10).Replace('\', '\\').Replace('"', '\"')
		$lines += '"{0}" "{1}"' -f $key, $value
	}
	($lines + '}') -join [char]10
}

function Assert-WorkshopPackage($Package, [string]$Directory) {
	$actual = Get-WorkshopFiles $Directory $Package.WorkshopId $Package.ModName
	Assert-WorkshopFiles $Package.Files $actual
	if ($actual[$Package.Target] -cne $Package.Sha256) { throw 'Package hash mismatch.' }
	$mod = Read-TModMetadata "$Directory/$($Package.Target)"
	if ($mod.Version.ToString() -cne $Package.Version) { throw "Package mod version differs from report.json ($($Package.Version))." }
	if ($mod.Name -cne $Package.ModName) { throw "Package internal name differs from report.json ($($Package.ModName))." }
	if ($mod.TmlVersion.ToString() -cne $Package.TmlVersion) { throw "Package tML version differs from report.json ($($Package.TmlVersion))." }
}
