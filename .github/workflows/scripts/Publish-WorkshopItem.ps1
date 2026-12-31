#Requires -Version 7.4
[CmdletBinding()]
param(
	[Parameter(Mandatory)][ValidateSet('Prepare','Upload')][string]$Stage,
	[Parameter(Mandatory)][string]$Root,
	[Parameter(Mandatory)][string]$Environment,
	[Parameter(Mandatory)][string]$ModName,
	[switch]$DryRun
)
$ErrorActionPreference = 'Stop'
. "$PSScriptRoot/Steam.ps1"

$id = $env:STEAM_WORKSHOP_ID
Assert-WorkshopTarget $env:STEAM_APP_ID $id $ModName $Environment
$publish = "$Root/Publish"
$release = "$Root/Release"
$manifest = Get-Content -LiteralPath "$release/release-manifest.json" -Raw | ConvertFrom-Json
$hash = if ($Environment -ceq 'steam-production') { $manifest.sha256 } else { $env:STEAM_TEST_SHA256 }

if ($Stage -eq 'Prepare') {
	Invoke-WebRequest 'https://steamcdn-a.akamaihd.net/client/installer/steamcmd.zip' -OutFile "$Root/steamcmd.zip" -TimeoutSec 60
	$before = Get-SteamItem $id
	$before | ConvertTo-Json | Set-Content -LiteralPath "$Root/before.json"
	$current = Get-SteamDownload $Root $id
	$params = @{
		ModFile = "$release/$ModName.tmod"
		ModName = $ModName
		Environment = $Environment
		WorkshopId = $id
		WorkshopDirectory = $current
		OutputDirectory = $publish
		SourceDirectory = $release
		DryRun = $DryRun
	}
	$package = & "$PSScriptRoot/New-WorkshopPackage.ps1" @params
	if ($package.Sha256 -ne $hash) { throw "Prepared $ModName.tmod does not match the approved SHA256." }
	if ($package.Version -cne $manifest.version) { throw "Prepared version $($package.Version) differs from release version $($manifest.version)." }
	$upload = Test-SteamUploadRequired $package.DryRun $package.AlreadyPublished
	if ($upload) {
		# Older listings may advertise a newer version than the cached download. Never write this marker.
		if ($before.Description -match "\[quote=GithubActions\(Don't Modify\)\]Version Summary:? ([^\[]+)\[/quote\]") {
			foreach ($pair in $Matches[1].Trim().Split(';')) {
				$tml, $version = $pair.Split(':')
				if (([version]$tml).ToString(2) -eq ([version]$package.TmlVersion).ToString(2) -and
					[version]$version -ge [version]$package.Version) { throw "Workshop summary already advertises this or a newer version ($version on tML $tml, requested $($package.Version))." }
			}
		}
		$null = New-SteamClient $Root 'upload-client'
	}
	"upload=$($upload.ToString().ToLowerInvariant())" >> $env:GITHUB_OUTPUT
	"## $Environment / $($manifest.tag)" >> $env:GITHUB_STEP_SUMMARY
	"Dry run = $($package.DryRun), already published = $($package.AlreadyPublished)" >> $env:GITHUB_STEP_SUMMARY
	"$($package.Target) / SHA256 $($package.Sha256)" >> $env:GITHUB_STEP_SUMMARY
	return
}

$package = Get-Content -LiteralPath "$publish/report.json" -Raw | ConvertFrom-Json -AsHashtable
$before = Get-Content -LiteralPath "$Root/before.json" -Raw | ConvertFrom-Json
if ($package.WorkshopId -cne $id) { throw "Prepared Workshop ID differs from STEAM_WORKSHOP_ID ($id)." }
if ($package.ModName -cne $ModName) { throw "Prepared mod name differs from $ModName." }
if ($package.Sha256 -ne $hash) { throw "Prepared $ModName.tmod report differs from the approved SHA256." }

# Only this step is given credentials. Do not pass either secret to child processes.
$username = $env:STEAM_USERNAME
$config = $env:STEAM_CONFIG_VDF
$env:STEAM_USERNAME = $env:STEAM_CONFIG_VDF = $null
if (!(Test-SteamUploadRequired ($DryRun -or $package.DryRun) $package.AlreadyPublished)) { throw 'Upload disabled.' }
if (!$username) { throw "Missing STEAM_USERNAME in $Environment." }
if ($username -notmatch '\A[a-zA-Z0-9_]{2,64}\z') { throw 'Invalid STEAM_USERNAME. Expected 2 to 64 letters, digits or underscores.' }
if ([string]::IsNullOrWhiteSpace($config)) { throw "Missing STEAM_CONFIG_VDF in $Environment." }
try { $configBytes = [Convert]::FromBase64String($config) }
catch [FormatException] { throw 'Invalid STEAM_CONFIG_VDF. Encode the SteamCMD config.vdf file as Base64.' }
$client = Get-Item -LiteralPath "$Root/upload-client"
if (!$client.PSIsContainer -or $client.Attributes.HasFlag([IO.FileAttributes]::ReparsePoint)) { throw 'Invalid Steam client directory.' }
$vdf = (Get-Item -LiteralPath "$publish/publish.vdf").FullName
if ((Get-FileSha256 $vdf) -ne $package.VdfSha256) { throw 'VDF changed.' }
if ((Get-FileSha256 "$publish/icon_workshop.png") -ne $package.PreviewSha256) { throw 'Workshop preview changed.' }
Assert-WorkshopPackage $package "$publish/Workshop"
$latest = Get-SteamItem $id
foreach ($field in 'Updated','Description','Preview') {
	if ($latest.$field -cne $before.$field) { throw "Workshop item $id changed during preparation ($field). Prepare a new package." }
}
$null = [IO.Directory]::CreateDirectory("$client/config")
$auth = "$client/config/config.vdf"
try {
	[IO.File]::WriteAllBytes($auth, $configBytes)
	Invoke-SteamClient $client ('+@ShutdownOnFailedCommand 1 +@NoPromptForPassword 1 +login {0} +workshop_build_item "{1}" +quit' -f $username, $vdf) Upload $id
}
finally { [IO.File]::Delete($auth) }

"SteamCMD confirmed submission of $($manifest.tag) to Workshop item $id." >> $env:GITHUB_STEP_SUMMARY
