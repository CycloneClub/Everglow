#Requires -Version 7.0
[CmdletBinding()]
param(
	[Parameter(Mandatory)][string]$TmlDirectory,
	[Parameter(Mandatory)][string]$OutputDirectory
)
$ErrorActionPreference = 'Stop'
$sources = (Resolve-Path -LiteralPath "$PSScriptRoot/../../../Sources").Path
$output = New-Item -ItemType Directory -Path $OutputDirectory

# The test output has tML and its dependencies (including DotNetZip) side by side.
$tml = [Reflection.Assembly]::LoadFrom("$sources/Everglow.UnitTests/bin/Release/net8.0/tModLoader.dll")
$type = $tml.GetType('Terraria.ModLoader.Core.TmodFile', $true)
$config = Get-Content -LiteralPath "$sources/Everglow/obj/BuildConfig.json" -Raw | ConvertFrom-Json
$package = Join-Path $config.ModDirectory 'Everglow.tmod'
$constructor = $type.GetConstructor('Instance,NonPublic,Public', $null, [type[]]@([string], [string], [version]), $null)
$mod = $constructor.Invoke(@([string]$package, $null, $null))
$scope = $mod.Open()
try {
	$effects = foreach ($file in Get-ChildItem -LiteralPath $sources -Recurse -File -Filter '*.fx' | Sort-Object FullName) {
		$path = [IO.Path]::GetRelativePath($sources, $file.FullName).Replace('\', '/')
		if ($path -match '/(bin|obj)/' -or $path -match '^(Everglow\.Scripts|Modules/(IIID|TwilightForest|ZY))/') { continue }
		$asset = [IO.Path]::ChangeExtension($path, '.xnb') -replace '^Everglow\.Function/', 'Commons/' -replace '^Modules/', ''
		if ($asset.StartsWith('Example/')) {
			# The solution builds Example but the Release package excludes it.
			$bytes = [IO.File]::ReadAllBytes("$sources/Modules/Example/bin/Release/net8.0/Assets/" + $asset.Substring(8))
		}
		else {
			if (!$mod.HasFile($asset)) { throw "Missing packaged shader for $path ($asset)" }
			$bytes = $mod.GetBytes($asset)
		}
		[pscustomobject]@{
			path = "Sources/$path"
			source = [IO.File]::ReadAllText($file.FullName)
			xnb = [Convert]::ToBase64String($bytes)
		}
	}
}
finally {
	$scope.Dispose()
}
if (!$effects) { throw 'No shader inputs found.' }
ConvertTo-Json -InputObject @($effects) -Compress | Set-Content -LiteralPath "$output/effects.json" -Encoding utf8NoBOM
Write-Host "Prepared $($effects.Count) effects from the Release build."

foreach ($platform in 'Linux', 'Linux-arm64') {
	$native = Join-Path $TmlDirectory "Libraries/Native/$platform"
	$target = New-Item -ItemType Directory -Path "$output/$platform"
	Copy-Item -LiteralPath "$native/libFNA3D.so.0" -Destination $target.FullName
	# Some tML ARM64 packages omit the version suffix on the SDL filename.
	$sdl = if (Test-Path -LiteralPath "$native/libSDL2-2.0.so.0") { 'libSDL2-2.0.so.0' } else { 'libSDL2-2.0.so' }
	Copy-Item -LiteralPath "$native/$sdl" -Destination "$target/libSDL2-2.0.so.0"
}

# Both macOS architectures are slices of the same universal libraries.
$osx = New-Item -ItemType Directory -Path "$output/OSX"
foreach ($library in 'libFNA3D.0.dylib','libSDL2-2.0.0.dylib') {
	Copy-Item -LiteralPath "$TmlDirectory/Libraries/Native/OSX/$library" -Destination $osx.FullName
}
