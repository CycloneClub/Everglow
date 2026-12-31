#Requires -Version 7.4
. "$PSScriptRoot/Workshop.ps1"

function Get-SteamItem([string]$WorkshopId) {
	$uri = 'https://api.steampowered.com/ISteamRemoteStorage/GetPublishedFileDetails/v1/'
	$result = Invoke-RestMethod -Uri $uri -Method Post -Body @{ itemcount = 1; 'publishedfileids[0]' = $WorkshopId } -TimeoutSec 30
	$item = @($result.response.publishedfiledetails)[0]
	$context = "Steam metadata lookup for Workshop item $WorkshopId"
	if ($null -eq $item.result) { throw "$context returned no result code." }
	if ($item.result -ne 1) { throw "$context failed with Steam result $($item.result)." }
	if ([string]$item.publishedfileid -cne $WorkshopId) { throw "$context returned a different publishedfileid." }
	if ($item.consumer_app_id -ne 1281930) { throw "$context expected consumer_app_id 1281930, got '$($item.consumer_app_id)'." }
	if (!$item.description) { throw "$context returned no description." }
	if (!$item.title) { throw "$context returned no title." }
	if ($null -eq $item.visibility) { throw "$context returned no visibility." }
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
	if ($process.ExitCode -notin 0,7) { throw "SteamCMD bootstrap failed for $Name (exit $($process.ExitCode))." }
	$client
}

function Invoke-SteamClient([string]$Client, [string]$Arguments, [string]$Operation, [string]$WorkshopId) {
	# Never print or upload raw SteamCMD output. The login step can disclose account information.
	$process = Start-Process "$Client/steamcmd.exe" -ArgumentList $Arguments -WorkingDirectory $Client -WindowStyle Hidden -Wait -PassThru -RedirectStandardOutput "$Client/out.log" -RedirectStandardError "$Client/error.log"
	$log = (Get-Content -LiteralPath "$Client/out.log","$Client/error.log") -join [char]10
	Assert-SteamResult $log $process.ExitCode $Operation $WorkshopId
}

function Assert-SteamResult([string]$Log, [int]$ExitCode, [ValidateSet('Download','Upload')][string]$Operation, [string]$WorkshopId) {
	# Report only known diagnostics. Never interpolate arbitrary client output or the login command.
	$context = "SteamCMD $Operation failed (app 1281930, item $WorkshopId, exit $ExitCode)."
	switch -Regex ($Log) {
		'License expired|session expired|Invalid Password|Account Logon Denied|Logon Failure|Login Failure|Not logged on|Steam Guard (?:code|challenge|required)|\(Steam Guard\)' {
			# Only the matched, fixed phrase can be shown. Downloads never use the upload secrets.
			if ($Operation -eq 'Download') { throw "$context Anonymous login failed ($($Matches[0]))." }
			throw "$context Steam login failed ($($Matches[0])). Check STEAM_USERNAME and refresh STEAM_CONFIG_VDF after local authentication."
		}
		'Access Denied|Insufficient Privileges?|Permission Denied' { throw "$context Steam reported $($Matches[0]). Check Workshop item permissions." }
		'Rate Limit Exceeded|Too many requests' { throw "$context Steam reported a rate limit." }
		'File Not Found' { throw "$context Steam reported File Not Found." }
		'Timed out|\(Timeout\)|Connection timeout' { throw "$context SteamCMD reported a timeout." }
		'No Connection|Failed to connect|Connection Failed|Connection refused' { throw "$context Steam connection failed." }
		'Committing update\.\.\.\s*(FAILED|ERROR)' { throw "$context SteamCMD reported a commit failure without a recognized reason." }
		'(?m)^\s*(ERROR\b|FAILED\b)|\.\.\.\s*(FAILED\b|ERROR\b)|\bERROR[:!]' { throw "$context SteamCMD reported an error without a recognized reason." }
	}
	if ($ExitCode -ne 0) { throw "$context Nonzero exit without a recognized Steam error." }
	if ($Operation -eq 'Download') { return }

	$receipts = [regex]::Matches($Log, '(?i)Success\.\s+Published File(?: ID)?\s*:?\s*([0-9]+)\b')
	foreach ($receipt in $receipts) {
		$id = $receipt.Groups[1].Value
		if ($id -cne $WorkshopId) { throw "$context Publication receipt named a different item ($id). Check Steam before retrying." }
	}
	# Some SteamCMD builds append "Unloading Steam API..." directly after the commit acknowledgement.
	if (!$receipts.Count -and $Log -notmatch '(?m)^\s*Committing update\.\.\.\s*Success\.(?=\s|Unloading Steam API|$)') {
		throw "$context Steam did not confirm publication. Check Steam before retrying."
	}
}

function Get-SteamDownload([string]$Root, [string]$WorkshopId) {
	# Preserve workshop.json and other tML channels when preparing the upload.
	$client = New-SteamClient $Root 'download-client'
	Invoke-SteamClient $client "+@ShutdownOnFailedCommand 1 +@NoPromptForPassword 1 +login anonymous +workshop_download_item 1281930 $WorkshopId validate +quit" Download $WorkshopId
	$directory = "$client/steamapps/workshop/content/1281930/$WorkshopId"
	if (!(Test-Path -LiteralPath "$directory/workshop.json" -PathType Leaf)) { throw "Steam download for item $WorkshopId is missing workshop.json." }
	$directory
}
