#Requires -Version 7.4
[CmdletBinding()]
param(
	[Parameter(Mandatory)][ValidateSet('Prepare','Upload','Verify','Public')][string]$Stage,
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
	# Use the publisher's view on retries so a pending update is not uploaded again.
	$session = if (!$DryRun) { Get-SteamSession }
	Invoke-WebRequest 'https://steamcdn-a.akamaihd.net/client/installer/steamcmd.zip' -OutFile "$Root/steamcmd.zip" -TimeoutSec 60
	$before = Get-SteamItem $id
	$before | ConvertTo-Json | Set-Content -LiteralPath "$Root/before.json"
	$current = Get-SteamDownload $Root $id $session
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
	$upload = !$package.DryRun -and !$package.AlreadyPublished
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
	if ($DryRun -or $package.DryRun) { throw 'Authenticated verification disabled in dry runs.' }
	$session = Get-SteamSession
	$null = Confirm-SteamRelease $Root $before $package -Session $session
	"Publisher download verified for $($manifest.tag), including SHA256 and all retained files." >> $env:GITHUB_STEP_SUMMARY
	return
}
if ($Stage -eq 'Public') {
	if (!(Confirm-SteamRelease $Root $before $package)) {
		$message = "Public availability of $($manifest.tag) not confirmed. Steam review or propagation may still be pending. No verification receipt issued."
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

if ($DryRun -or $package.DryRun -or $package.AlreadyPublished) { throw 'Upload disabled.' }
$session = Get-SteamSession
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
$log = Invoke-AuthenticatedSteam $client.FullName ('+workshop_build_item "{0}"' -f $vdf) $session
Assert-SteamUploadResult $log $id
