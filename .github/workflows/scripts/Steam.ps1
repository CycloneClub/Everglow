#Requires -Version 7.4
. "$PSScriptRoot/Workshop.ps1"

function Get-SteamItem([string]$WorkshopId) {
	$uri = 'https://api.steampowered.com/ISteamRemoteStorage/GetPublishedFileDetails/v1/'
	$result = Invoke-RestMethod -Uri $uri -Method Post -Body @{ itemcount = 1; 'publishedfileids[0]' = $WorkshopId } -TimeoutSec 30
	$item = $result.response.publishedfiledetails[0]
	if ($item.result -ne 1 -or [string]$item.publishedfileid -cne $WorkshopId -or
		$item.consumer_app_id -ne 1281930 -or !$item.description -or !$item.title -or $null -eq $item.visibility) {
		throw 'Steam did not return the expected existing Workshop item.'
	}
	[pscustomobject]@{
		Description = $item.description -replace '\r\n?', [char]10
		Preview = $item.preview_url
		Updated = $item.time_updated
	}
}

function Test-SteamUploadRequired([bool]$DryRun, [bool]$AlreadyPublished) {
	if ($DryRun -or $AlreadyPublished) { return $false }
	if ($env:GITHUB_REF -cne 'refs/heads/1.4.4' -or $env:GITHUB_EVENT_NAME -cne 'workflow_dispatch') {
		throw 'Uploads require a dispatch on 1.4.4.'
	}
	return $true
}

function New-SteamClient([string]$Root, [string]$Name) {
	$client = (New-Item -ItemType Directory -Path "$Root/$Name").FullName
	Expand-Archive -LiteralPath "$Root/steamcmd.zip" -DestinationPath $client
	$process = Start-Process "$client/steamcmd.exe" -ArgumentList '+quit' -WorkingDirectory $client -WindowStyle Hidden -Wait -PassThru -RedirectStandardOutput "$client/bootstrap.log" -RedirectStandardError "$client/bootstrap-error.log"
	if ($process.ExitCode -notin 0,7) { throw 'SteamCMD bootstrap failed.' }
	$client
}

function Invoke-SteamClient([string]$Client, [string]$Arguments) {
	# Never print or upload raw SteamCMD output. The login step can disclose account information.
	$process = Start-Process "$Client/steamcmd.exe" -ArgumentList $Arguments -WorkingDirectory $Client -WindowStyle Hidden -Wait -PassThru -RedirectStandardOutput "$Client/out.log" -RedirectStandardError "$Client/error.log"
	$log = (Get-Content -LiteralPath "$Client/out.log","$Client/error.log") -join [char]10
	if ($log -match 'License expired|Invalid Password|Steam Guard|Account Logon Denied|Logon Failure') {
		throw 'Steam authentication failed. Refresh the SteamCMD session with Steam Guard.'
	}
	if ($process.ExitCode -ne 0 -or $log -match '(?im)^\s*(ERROR!|FAILED)') {
		throw "SteamCMD failed (exit $($process.ExitCode)). Check Workshop permissions and connectivity."
	}
	$log
}

function Assert-SteamUploadResult([string]$Log, [string]$WorkshopId) {
	# Some SteamCMD builds append "Unloading Steam API..." directly after the commit acknowledgement.
	if ($Log -match '(?im)^\s*Committing update\.\.\.\s*(FAILED|ERROR)') { throw 'Steam did not confirm publication.' }
	if ($Log -match 'Success\.\s+Published File(?: ID)?\s*:?\s*([0-9]+)\b') {
		if ($Matches[1] -ceq $WorkshopId) { return }
	}
	elseif ($Log -match '(?m)^\s*Committing update\.\.\.\s*Success\.(?=\s|Unloading Steam API|$)') {
		return
	}
	throw 'Steam did not confirm publication. Recheck online state before retrying.'
}

function Get-SteamDownload([string]$Root, [string]$WorkshopId) {
	# Preserve workshop.json and other tML channels when preparing the upload.
	$client = New-SteamClient $Root 'download-client'
	$null = Invoke-SteamClient $client "+@ShutdownOnFailedCommand 1 +@NoPromptForPassword 1 +login anonymous +workshop_download_item 1281930 $WorkshopId validate +quit"
	$directory = "$client/steamapps/workshop/content/1281930/$WorkshopId"
	if (!(Test-Path -LiteralPath "$directory/workshop.json" -PathType Leaf)) { throw 'Steam download incomplete.' }
	$directory
}
