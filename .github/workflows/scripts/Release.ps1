#Requires -Version 7.4
# Shared by tag validation, draft creation, and Steam verification.
function Get-ReleaseVersion([string]$Tag) {
	if ($Tag -cnotmatch '\Av(?:0|[1-9][0-9]*)(?:\.(?:0|[1-9][0-9]*)){2}\z') {
		throw 'Expected vX.Y.Z without leading zeros.'
	}
	[version]$Tag.Substring(1)
}

function Get-ReleaseDraft([string]$Tag, [string]$Changelog) {
	$null = Get-ReleaseVersion $Tag
	$title = $null
	$body = [Collections.Generic.List[string]]::new()
	if (Test-Path -LiteralPath $Changelog -PathType Leaf) {
		$collect = $false
		foreach ($line in Get-Content -LiteralPath $Changelog -Encoding utf8) {
			# Stop at any version header, even if that version cannot be released by this workflow.
			if ($line -cmatch '^(v[0-9]+\.[0-9]+\.[0-9]+\S*)(?:[ \t]+-[ \t]+.+)?[ \t]*$') {
				$collect = $Matches[1] -ceq $Tag
				if ($collect) {
					if ($title) { throw "Duplicate changelog entry for $Tag." }
					$title = $line.TrimEnd()
				}
			}
			elseif ($collect) {
				$body.Add(($line -replace '^ - ', '- '))
			}
		}
	}
	$notes = ($body -join "`n").Trim([char]10)
	if ([string]::IsNullOrWhiteSpace($notes)) {
		Write-Warning "No changelog content for $Tag. Fill in the draft before publishing."
		$notes = "## 中文更新日志`n`n## English Changelog`n"
	}
	[pscustomobject]@{ Title = $title ?? "Everglow $Tag"; Body = $notes }
}

function Get-ReleaseBuild([string]$Tag, [string]$BuildFile) {
	$version = Get-ReleaseVersion $Tag
	$fields = @{}
	foreach ($line in Get-Content -LiteralPath $BuildFile) {
		if ($line -match '^\s*(version|modReferences)\s*=\s*(.*?)\s*$') {
			$fields.Add($Matches[1], $Matches[2])
		}
	}
	if (!$fields.version) { throw "Missing version in build.txt. Tag $Tag requires $version." }
	if ($fields.version -cne $version.ToString()) { throw "Tag $Tag requires version $version in build.txt, found '$($fields.version)'." }
	$dependencies = $fields.modReferences -split '\s*,\s*'
	if (($dependencies -join ',') -cne 'SubworldLibrary,ModLiquidLib') {
		throw 'Expected modReferences = SubworldLibrary, ModLiquidLib in build.txt. Review Workshop dependencies and CI load inputs.'
	}
	[pscustomobject]@{ Version = $version; Dependencies = $dependencies }
}

function Get-FileSha256([string]$Path) {
	(Get-FileHash -LiteralPath $Path -Algorithm SHA256).Hash.ToLowerInvariant()
}

function Read-TModMetadata([string]$ModFile) {
	# TmodFile: uncompressed header, signed data length, mod identity, file table, payloads.
	$reader = [IO.BinaryReader]::new([IO.File]::OpenRead((Resolve-Path -LiteralPath $ModFile).Path))
	try {
		if ([Text.Encoding]::ASCII.GetString($reader.ReadBytes(4)) -cne 'TMOD') { throw 'Invalid TMOD magic.' }
		$tml = [version]$reader.ReadString()
		if ($tml.Major -lt 2022 -or $tml.Major -ge 9999 -or $tml.Minor -notin (1..12)) { throw 'Unsupported tML version.' }
		$hash = $reader.ReadBytes(20)
		$null = $reader.ReadBytes(256)
		$length = $reader.ReadInt32()
		$stream = $reader.BaseStream
		$start = $stream.Position
		if ($length -le 0 -or $length -ne ($stream.Length - $start)) { throw 'Invalid TMOD data length.' }
		# SHA-1 is the format's internal integrity check. Release provenance uses SHA-256.
		if ([Convert]::ToHexString([Security.Cryptography.SHA1]::HashData($stream)) -cne [Convert]::ToHexString($hash)) {
			throw 'Corrupt TMOD payload.'
		}
		$stream.Position = $start
		$name = $reader.ReadString()
		$version = [version]$reader.ReadString()
		$count = $reader.ReadInt32()
		if ($count -lt 1 -or $count -gt 100000) { throw 'Invalid TMOD entry count.' }
		$offset = 0L
		$info = $null
		for ($i = 0; $i -lt $count; $i++) {
			$entry = $reader.ReadString()
			$size = $reader.ReadInt32()
			$stored = $reader.ReadInt32()
			if ($size -lt 0 -or $stored -lt 0) { throw 'Invalid TMOD entry length.' }
			if ($entry -ceq 'Info') {
				if ($info -or $size -gt 1MB -or $stored -gt 1MB) { throw 'Invalid TMOD Info entry.' }
				$info = @{ Offset = $offset; Size = $size; Stored = $stored }
			}
			$offset += $stored
		}
		if (!$info -or $stream.Position + $offset -ne $stream.Length) { throw 'Invalid TMOD file table.' }
		$stream.Position += $info.Offset
		$payload = [IO.MemoryStream]::new($reader.ReadBytes($info.Stored))
		if ($info.Stored -ne $info.Size) {
			$payload = [IO.Compression.DeflateStream]::new($payload, [IO.Compression.CompressionMode]::Decompress)
		}
		try {
			$bytes = [byte[]]::new($info.Size)
			$payload.ReadExactly($bytes, 0, $bytes.Length)
			if ($payload.ReadByte() -ne -1) { throw 'Invalid TMOD Info length.' }
		}
		finally { $payload.Dispose() }
		# Solaestas ModBuilder writes reference lists before version in BuildProperties.
		$properties = [IO.BinaryReader]::new([IO.MemoryStream]::new($bytes))
		$dependencies = @()
		try {
			while (($key = $properties.ReadString()) -cne 'version') {
				if ($key -cin 'dllReferences','modReferences','weakReferences','sortAfter','sortBefore') {
					while ($value = $properties.ReadString()) {
						if ($key -ceq 'modReferences') { $dependencies += $value }
					}
				}
				elseif ($key -ceq 'author') { $null = $properties.ReadString() }
				else { throw "Unsupported Info key before version: $key" }
			}
			if ($properties.ReadString() -cne $version.ToString()) { throw 'TMOD Info version mismatch.' }
		}
		finally { $properties.Dispose() }
		[pscustomobject]@{
			Name = $name
			Version = $version
			TmlVersion = $tml
			Channel = [version]$tml.ToString(2)
			Dependencies = $dependencies
		}
	}
	finally { $reader.Dispose() }
}

function Get-ReleaseManifest([string]$Tag, [string]$Commit, [string]$RunId, [string]$ModFile, [string]$BuildFile) {
	$build = Get-ReleaseBuild $Tag $BuildFile
	$mod = Read-TModMetadata $ModFile
	if ($mod.Name -cne 'Everglow') { throw 'Packaged mod internal name must be Everglow.' }
	if ($mod.Version -ne $build.Version) { throw "Packaged mod version $($mod.Version) differs from build.txt version $($build.Version)." }
	if (($mod.Dependencies -join ',') -cne ($build.Dependencies -join ',')) {
		throw "Packaged mod dependencies differ from build.txt. Expected $($build.Dependencies -join ', ')."
	}
	if ($Commit -cnotmatch '\A[0-9a-f]{40}\z') { throw 'Invalid release commit SHA.' }
	if ($RunId -notmatch '\A[1-9][0-9]*\z') { throw 'Invalid release workflowRunId.' }
	[ordered]@{
		mod = $mod.Name
		version = $mod.Version.ToString()
		tag = $Tag
		commit = $Commit
		tModLoaderVersion = $mod.TmlVersion.ToString()
		sha256 = Get-FileSha256 $ModFile
		workflowRunId = $RunId
		dependencies = $mod.Dependencies
	}
}

function Get-VerifiedReleaseManifest([string]$Directory, [string]$Tag, [string]$Commit) {
	$manifest = Get-Content -LiteralPath "$Directory/release-manifest.json" -Raw | ConvertFrom-Json -AsHashtable
	$expected = Get-ReleaseManifest $Tag $Commit $manifest.workflowRunId "$Directory/Everglow.tmod" "$Directory/build.txt"
	foreach ($key in $expected.Keys) {
		if (($expected[$key] -join ',') -cne ($manifest[$key] -join ',')) { throw "Release manifest mismatch: $key" }
	}
	$checksum = (Get-Content -LiteralPath "$Directory/Everglow.tmod.sha256" -Raw).TrimEnd()
	if ($checksum -cne "$($expected.sha256)  Everglow.tmod") { throw "Everglow.tmod.sha256 must contain '$($expected.sha256)  Everglow.tmod'." }
	$expected
}

function Invoke-ReleaseGh {
	$result = & gh @args
	if ($LASTEXITCODE -ne 0) {
		$operation = "gh $($args[0]) $($args[1])"
		if ($args[0] -eq 'attestation') { $operation += " $([IO.Path]::GetFileName($args[2]))" }
		throw "GitHub CLI failed running $operation (exit $LASTEXITCODE)."
	}
	$result
}

function Get-VerifiedReleaseCommit([string]$Tag, [string]$ExpectedCommit, [switch]$NewRelease) {
	$null = Get-ReleaseVersion $Tag
	$repo = "repos/$env:GITHUB_REPOSITORY"
	$object = (Invoke-ReleaseGh api "$repo/git/ref/tags/$Tag" | ConvertFrom-Json).object
	if ($object.type -eq 'tag') {
		$object = (Invoke-ReleaseGh api "$repo/git/tags/$($object.sha)" | ConvertFrom-Json).object
	}
	if ($object.type -ne 'commit' -or $object.sha -cnotmatch '\A[0-9a-f]{40}\z') { throw 'Invalid tag target.' }
	$commit = $object.sha
	if ($ExpectedCommit -and $commit -cne $ExpectedCommit) { throw "The release tag moved. $Tag now points to $commit." }
	$status = Invoke-ReleaseGh api "$repo/compare/$commit...1.4.4" --jq .status
	if ($status -notin 'ahead','identical') { throw 'The tagged commit is not an ancestor of 1.4.4.' }
	if ($NewRelease) {
		$tags = @(Invoke-ReleaseGh api "$repo/releases?per_page=100" --paginate --jq '.[].tag_name')
		if ($tags -ccontains $Tag) { throw 'This release or draft already exists.' }
	}
	$commit
}

function Get-PublishedReleaseCommit([string]$Tag, [string]$ExpectedCommit) {
	$commit = Get-VerifiedReleaseCommit $Tag $ExpectedCommit
	$release = Invoke-ReleaseGh release view $Tag --json 'tagName,isDraft,isPrerelease' | ConvertFrom-Json
	if ($release.tagName -cne $Tag) { throw "GitHub returned a release with a different tag than $Tag." }
	if ($release.isDraft) { throw "Expected a published stable release. $Tag is still a draft." }
	if ($release.isPrerelease) { throw "Expected a published stable release. $Tag is a prerelease." }
	$commit
}
