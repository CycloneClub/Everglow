#Requires -Version 7.0
[CmdletBinding()]
param(
	[string]$ModFile,
	[string]$BaselineFile,
	[switch]$CheckBuilder,
	[switch]$ExpectModSource,
	[ValidateSet('1.4.4', '1.4.5')][string]$TargetVersion = '1.4.4',
	[string]$SourcesDirectory = "$PSScriptRoot/../../../Sources"
)
$ErrorActionPreference = 'Stop'
$sources = (Resolve-Path -LiteralPath $SourcesDirectory).Path
$modDirectory = (Resolve-Path -LiteralPath "$sources/Everglow").Path
if (!$ModFile) { $ModFile = "$sources/../out/local/Everglow.tmod" }

# The migration branch can use the legacy Workshop filename or have no translations yet.
$textFiles = @('build.txt', 'description.txt') + @(
	Get-ChildItem -LiteralPath $modDirectory -File -Filter '*.txt' |
		Where-Object { $_.Name -cmatch '^(description_.+|workshop_description|changelog)\.txt$' } |
		ForEach-Object { $_.Name }
)

# Read the TMOD directory independently of the builder. Only inflate the metadata under test.
function Read-ModPackage([string]$Path) {
	$file = [IO.File]::OpenRead((Resolve-Path -LiteralPath $Path).Path)
	$reader = [IO.BinaryReader]::new($file)
	try {
		if ([Text.Encoding]::ASCII.GetString($reader.ReadBytes(4)) -cne 'TMOD') { throw "Invalid TMOD header in $Path" }
		$buildVersion = $reader.ReadString()
		$hash = [BitConverter]::ToString($reader.ReadBytes(20)).Replace('-', '')
		$file.Position += 256 # Signature
		$size = $reader.ReadInt32()
		$start = $file.Position
		if ($size -ne $file.Length - $start -or (Get-FileHash -InputStream $file -Algorithm SHA1).Hash -cne $hash) {
			throw "Invalid TMOD payload in $Path"
		}
		$file.Position = $start
		if ($reader.ReadString() -cne 'Everglow') { throw "Expected Everglow in $Path" }
		$version = $reader.ReadString()
		$count = $reader.ReadInt32()
		$entries = [hashtable]::new([StringComparer]::Ordinal)
		$selected = @{}
		$offset = 0L
		for ($i = 0; $i -lt $count; $i++) {
			$name = $reader.ReadString()
			$length = $reader.ReadInt32()
			$packed = $reader.ReadInt32()
			if ($length -lt 0 -or $packed -lt 0 -or $packed -gt $length -or ($packed -eq 0 -and $length -gt 0)) { throw "Invalid lengths for $name" }
			$entries.Add($name, $length)
			if ($name -ceq 'Info' -or $name -cin $textFiles) {
				$selected[$name] = @{ Offset = $offset; Packed = $packed }
			}
			$offset += $packed
		}
		$start = $file.Position
		if ($start + $offset -ne $file.Length) { throw "Invalid file table in $Path" }
		$content = @{}
		foreach ($name in $selected.Keys) {
			$entry = $selected[$name]
			$file.Position = $start + $entry.Offset
			$bytes = $reader.ReadBytes($entry.Packed)
			if ($entry.Packed -ne $entries[$name]) {
				$stream = [IO.Compression.DeflateStream]::new([IO.MemoryStream]::new($bytes), [IO.Compression.CompressionMode]::Decompress)
				$output = [IO.MemoryStream]::new()
				try { $stream.CopyTo($output); $bytes = $output.ToArray() }
				finally { $stream.Dispose(); $output.Dispose() }
			}
			if ($bytes.Length -ne $entries[$name]) { throw "Invalid content length for $name" }
			$content[$name] = $bytes
		}
		return @{ Files = $entries; Content = $content; Version = $version; BuildVersion = $buildVersion }
	}
	finally { $reader.Dispose() }
}

# Info uses empty-string terminators for both reference lists and the full record.
function Read-ModInfo([byte[]]$Bytes) {
	$reader = [IO.BinaryReader]::new([IO.MemoryStream]::new($Bytes))
	$info = [hashtable]::new([StringComparer]::Ordinal)
	try {
		while ($tag = $reader.ReadString()) {
			$value = switch -CaseSensitive -Regex ($tag) {
				'^(dllReferences|modReferences|weakReferences|sortBefore|sortAfter)$' {
					while ($item = $reader.ReadString()) { $item }
				}
				'^(displayName(\..+)?|author|version|buildVersion|description|homepage|eacPath|modSource)$' { $reader.ReadString() }
				'^(noCompile|!playableOnPreview|!hideCode|!hideResources|includeSource|translationMod|libraryMod)$' { $true }
				'^side$' { $reader.ReadByte() }
				default { throw "Unknown Info tag $tag" }
			}
			$info.Add($tag, $value)
		}
		if ($reader.BaseStream.Position -ne $Bytes.Length) { throw 'Trailing data in Info.' }
		return $info
	}
	finally { $reader.Dispose() }
}

function Read-BuildSettings([string]$Directory) {
	$settings = @{}
	foreach ($line in Get-Content -LiteralPath "$Directory/build.txt" -Encoding UTF8) {
		if ($line -match '^([^=]+)=(.*)$' -and $Matches[2].Trim()) {
			$settings[$Matches[1].Trim()] = $Matches[2].Trim()
		}
	}
	if (!$settings.displayName) { throw "Missing default displayName in $Directory/build.txt" }
	return $settings
}

function Test-DisplayNames($Metadata, $Settings, $GameVersion) {
	if ($GameVersion -eq '1.4.4') {
		if ($Metadata.displayName -cne $Settings.displayName -or ($Metadata.Keys -like 'displayName.*')) {
			throw 'Expected only legacy displayName for 1.4.4.'
		}
		return
	}

	# In 1.4.5 even an untranslated mod uses displayName.en-US.
	$expected = @{ 'displayName.en-US' = $Settings.displayName }
	foreach ($key in $Settings.Keys -like 'displayName.*') { $expected[$key] = $Settings[$key] }
	$names = @($Metadata.Keys -match '^displayName(\.|$)')
	if ($names.Count -ne $expected.Count) { throw "Unexpected display names for 1.4.5: $($names -join ', ')" }
	foreach ($key in $expected.Keys) {
		if ($Metadata[$key] -cne $expected[$key]) { throw "Incorrect $key for 1.4.5." }
	}
}

$package = Read-ModPackage $ModFile
$files = $package.Files
$props = [xml](Get-Content -LiteralPath "$sources/Directory.Build.props" -Raw)
$modules = @('Core', 'Function') + ($props.Project.PropertyGroup.Modules -split ';')
$required = @('Info', 'Everglow.dll', 'icon.png') + $textFiles + ($modules | ForEach-Object { "lib/Everglow.$_.dll" })
if ($TargetVersion -eq '1.4.5') { $required += 'icon_small.png' }
foreach ($name in $required) {
	if (-not $files[$name]) { throw "Missing or empty package entry $name" }
}
$shaders = @($files.Keys -clike '*.xnb')
if (-not $shaders.Count) { throw 'No compiled shaders found.' }
if ($shaders -match '(^|/)(bin|obj)/') { throw 'Compiled shader has an output directory in its logical path.' }
foreach ($name in $textFiles) {
	if ([Convert]::ToBase64String($package.Content[$name]) -cne [Convert]::ToBase64String([IO.File]::ReadAllBytes("$modDirectory/$name"))) {
		throw "Packaged $name differs from the source."
	}
}

$info = Read-ModInfo $package.Content.Info
$tools = '(^|/)([^/]*(ModBuilder|ModGenerator|ShaderBuilder)|Everglow\.Tasks|Microsoft\.(Build|CodeAnalysis|Xna\.Framework)|BepInEx\.AssemblyPublicizer|Krafs\.Publicizer|Newtonsoft\.Json|System\.Reflection\.MetadataLoadContext)([./]|$)'
$leaks = @($files.Keys -match $tools) + @($info.dllReferences -match $tools)
if ($leaks.Count) { throw "Build tools in package or Info: $($leaks -join ', ')" }
$libraries = @($files.Keys -clike 'lib/*.dll') -creplace '^lib/|\.dll$', ''
if (Compare-Object $libraries $info.dllReferences -CaseSensitive) { throw 'Info.dllReferences differs from packaged libraries.' }

$build = Read-BuildSettings $modDirectory
if ($package.Version -cne $build.version -or $info.version -cne $build.version -or $info.buildVersion -cne $package.BuildVersion) {
	throw 'Inconsistent package versions.'
}
foreach ($field in 'author', 'homepage') {
	if ($info[$field] -cne $build[$field]) { throw "Invalid Info.$field" }
}
if ($info.description -cne [IO.File]::ReadAllText("$modDirectory/description.txt")) { throw 'Invalid Info.description.' }
if (Compare-Object ($build.modReferences -split '\s*,\s*') $info.modReferences -CaseSensitive) { throw 'Invalid Info.modReferences.' }
Test-DisplayNames $info $build $TargetVersion
if ($ExpectModSource) {
	if ($info.modSource -ne $modDirectory) { throw 'Invalid Workshop source directory.' }
}
elseif ($info.ContainsKey('modSource')) { throw 'Unexpected local source directory in package.' }

if ($CheckBuilder) {
	$assemblyPath = "$PSScriptRoot/../ModBuilder/bin/Release/netstandard2.0/Solaestas.tModLoader.ModBuilder.dll"
	$null = [Reflection.Assembly]::LoadFrom((Resolve-Path -LiteralPath $assemblyPath).Path)

	# Keep the tML version fixed across game versions, then exercise a developer build.
	$cases = @(
		@{ Game = '1.4.4'; Identifier = '1.4.4.9+2026.1.1|2026.1|stable|Stable|unknown|0'; Channel = 'Stable' }
		@{ Game = '1.4.5'; Identifier = '1.4.5.8+2026.1.1|2026.1|dev-fixes|Stable|unknown|0'; Channel = 'Stable' }
		@{ Game = '1.4.5'; Identifier = '1.4.5.8+2026.1.1|2026.1|stable|Preview|unknown|0'; Channel = 'Preview' }
		@{ Game = '1.4.5'; Identifier = '1.4.5.8+9999.0|0.0|1.4.5|dev|unknown|0'; Channel = 'Developer' }
	)
	foreach ($directory in $modDirectory, "$PSScriptRoot/Fixtures/Localized") {
		$settings = Read-BuildSettings $directory
		foreach ($case in $cases) {
			$version = [Solaestas.tModLoader.ModBuilder.ModLoader.BuildInfo]::new($case.Identifier, 'Legacy')
			if ($version.Channel.ToString() -cne $case.Channel) { throw "Wrong build channel for $($case.Identifier)" }
			$properties = [Solaestas.tModLoader.ModBuilder.ModLoader.BuildProperties]::ReadBuildFile($directory, $version)
			$record = Read-ModInfo ($properties.ToBytes())
			Test-DisplayNames $record $settings $case.Game
			$expectedVersion = ($case.Identifier -split '[+|]')[1]
			if ($record.buildVersion -cne $expectedVersion) { throw "Unexpected tML version for $($case.Identifier)" }
		}
	}
	Write-Host 'PASS: 1.4.4 and 1.4.5 display name serialization.'
}

if ($BaselineFile) {
	$baseline = Read-ModPackage $BaselineFile
	$diff = [Collections.Generic.HashSet[string]]::new([string[]]$baseline.Files.Keys, [StringComparer]::Ordinal)
	$diff.SymmetricExceptWith([string[]]$files.Keys)
	if ($diff.Count) { throw "Package file list changed: $(($diff | Select-Object -First 10) -join ', ')" }
	foreach ($name in $files.Keys) {
		# Metadata and compiled assemblies can differ between builds of the same source.
		if ($name -cne 'Info' -and $name -notmatch '\.(dll|pdb)$' -and $files[$name] -ne $baseline.Files[$name]) {
			throw "Uncompressed resource length changed for $name"
		}
	}
}
Write-Host "PASS: Everglow $($package.Version) for $TargetVersion, $($files.Count) entries, $($libraries.Count) libraries, $($shaders.Count) shaders."
