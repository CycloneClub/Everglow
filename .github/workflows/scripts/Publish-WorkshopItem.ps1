#Requires -Version 7.4
[CmdletBinding()]
param(
	[Parameter(Mandatory)][ValidateSet('Prepare','Upload','Verify')][string]$Stage,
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
	if ($package.Sha256 -ne $hash -or $package.Version -cne $manifest.version) { throw 'Unexpected package content.' }
	$upload = Test-SteamUploadRequired $package.DryRun $package.AlreadyPublished
	if ($upload) {
		# Older listings may advertise a newer version than the cached download. Never write this marker.
		if ($before.Description -match "\[quote=GithubActions\(Don't Modify\)\]Version Summary:? ([^\[]+)\[/quote\]") {
			foreach ($pair in $Matches[1].Trim().Split(';')) {
				$tml, $version = $pair.Split(':')
				if (([version]$tml).ToString(2) -eq ([version]$package.TmlVersion).ToString(2) -and
					[version]$version -ge [version]$package.Version) { throw 'Workshop summary already advertises this or a newer version.' }
			}
		}
		$null = New-SteamClient $Root 'upload-client'
	}
	"upload=$($upload.ToString().ToLowerInvariant())" >> $env:GITHUB_OUTPUT
	"existing=$($package.AlreadyPublished.ToString().ToLowerInvariant())" >> $env:GITHUB_OUTPUT
	"## $Environment / $($manifest.tag)" >> $env:GITHUB_STEP_SUMMARY
	"Dry run = $($package.DryRun), already published = $($package.AlreadyPublished)" >> $env:GITHUB_STEP_SUMMARY
	"$($package.Target) / SHA256 $($package.Sha256)" >> $env:GITHUB_STEP_SUMMARY
	return
}

$package = Get-Content -LiteralPath "$publish/report.json" -Raw | ConvertFrom-Json -AsHashtable
$before = Get-Content -LiteralPath "$Root/before.json" -Raw | ConvertFrom-Json
if ($package.WorkshopId -cne $id -or $package.ModName -cne $ModName -or $package.Sha256 -ne $hash) { throw 'Package mismatch.' }
if ($Stage -eq 'Verify') {
	if (!(Confirm-SteamRelease $Root $before $package)) {
		$message = "Public availability of $($manifest.tag) not confirmed. Steam review or propagation may still be pending. Do not re-upload."
		Write-Warning $message
		$message >> $env:GITHUB_STEP_SUMMARY
		return
	}
	"Public download and metadata verified for $($manifest.tag)." >> $env:GITHUB_STEP_SUMMARY
	if (!$package.DryRun -and $Environment -ceq 'steam-production') {
		[ordered]@{
			tag = $manifest.tag
			commit = $manifest.commit
			sha256 = $package.Sha256
			workshopId = $id
			releaseRunId = $manifest.workflowRunId
			steamRunId = $env:GITHUB_RUN_ID
			verifiedAt = [datetime]::UtcNow.ToString('o')
		} | ConvertTo-Json | Set-Content -LiteralPath "$publish/steam-verified.json"
	}
	return
}

# Only this step is given credentials. Do not pass either secret to child processes.
$username = $env:STEAM_USERNAME
$config = $env:STEAM_CONFIG_VDF
$env:STEAM_USERNAME = $env:STEAM_CONFIG_VDF = $null
if (!(Test-SteamUploadRequired ($DryRun -or $package.DryRun) $package.AlreadyPublished)) { throw 'Upload disabled.' }
if ($username -notmatch '\A[a-zA-Z0-9_]{2,64}\z' -or !$config) { throw 'Steam credentials missing or invalid.' }
$client = Get-Item -LiteralPath "$Root/upload-client"
if (!$client.PSIsContainer -or $client.Attributes.HasFlag([IO.FileAttributes]::ReparsePoint)) { throw 'Invalid Steam client directory.' }
$vdf = (Get-Item -LiteralPath "$publish/publish.vdf").FullName
if ((Get-FileSha256 $vdf) -ne $package.VdfSha256) { throw 'VDF changed.' }
if ((Get-FileSha256 "$publish/icon_workshop.png") -ne $package.PreviewSha256) { throw 'Workshop preview changed.' }
Assert-WorkshopReadback $package "$publish/Workshop"
$latest = Get-SteamItem $id
if ($latest.Updated -ne $before.Updated -or $latest.Description -cne $before.Description -or $latest.Preview -cne $before.Preview) {
	throw 'Workshop changed during preparation.'
}
$null = [IO.Directory]::CreateDirectory("$client/config")
$auth = "$client/config/config.vdf"
try {
	[IO.File]::WriteAllBytes($auth, [Convert]::FromBase64String($config))
	$log = Invoke-SteamClient $client ('+@ShutdownOnFailedCommand 1 +@NoPromptForPassword 1 +login {0} +workshop_build_item "{1}" +quit' -f $username, $vdf)
	Assert-SteamUploadResult $log $id
}
finally { [IO.File]::Delete($auth) }

# Record submission separately. This receipt cannot authorize public release notifications.
[ordered]@{
	tag = $manifest.tag
	commit = $manifest.commit
	sha256 = $package.Sha256
	workshopId = $id
	steamRunId = $env:GITHUB_RUN_ID
	submittedAt = [datetime]::UtcNow.ToString('o')
} | ConvertTo-Json | Set-Content -LiteralPath "$publish/steam-submitted.json"
"SteamCMD confirmed submission of $($manifest.tag) to Workshop item $id." >> $env:GITHUB_STEP_SUMMARY
