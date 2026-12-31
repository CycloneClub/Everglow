#Requires -Version 7.4
. "$PSScriptRoot/Workshop.ps1"

function Get-SteamItem([string]$WorkshopId, [switch]$AllowNotFound) {
	$uri = 'https://api.steampowered.com/ISteamRemoteStorage/GetPublishedFileDetails/v1/'
	$result = Invoke-RestMethod -Uri $uri -Method Post -Body @{ itemcount = 1; 'publishedfileids[0]' = $WorkshopId } -TimeoutSec 30
	$item = $result.response.publishedfiledetails[0]
	if ($AllowNotFound -and $item.result -eq 9 -and [string]$item.publishedfileid -ceq $WorkshopId) { return $null }
	if ($item.result -ne 1 -or [string]$item.publishedfileid -cne $WorkshopId -or
		$item.consumer_app_id -ne 1281930 -or !$item.description -or !$item.title -or $null -eq $item.visibility) {
		throw 'Steam did not return the expected existing Workshop item.'
	}
	[pscustomobject]@{
		Title = $item.title
		Description = $item.description -replace '\r\n?', [char]10
		Visibility = $item.visibility
		Preview = $item.preview_url
		Tags = ($item.tags.tag | Sort-Object) -join '|'
		Updated = $item.time_updated
	}
}

function Get-SteamPreviewHash([uri]$Uri) {
	if (!$Uri.IsAbsoluteUri -or $Uri.Scheme -ne 'https' -or !$Uri.IsDefaultPort -or $Uri.UserInfo -or
		$Uri.Host -notmatch '(^|\.)(steamusercontent|steamstatic)\.com$') { throw 'Unexpected Steam preview URL.' }
	$response = Invoke-WebRequest -Uri $Uri -TimeoutSec 30 -MaximumRedirection 0
	[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([byte[]]$response.Content))
}

function Test-SteamMetadata($Before, $After, $Package) {
	foreach ($key in 'Title','Visibility','Tags') {
		if ($Before.$key -cne $After.$key) { throw "Workshop $key changed." }
	}
	if ((Get-WorkshopDescriptionHash $After.Description) -ne $Package.DescriptionSha256) {
		if ($After.Description -ceq $Before.Description) { return $false }
		throw 'Steam description mismatch.'
	}
	if ((Get-SteamPreviewHash $After.Preview) -ne $Package.PreviewSha256) {
		if ($After.Preview -ceq $Before.Preview) { return $false }
		throw 'Steam preview hash mismatch.'
	}
	return $true
}

function Get-SteamSession {
	$username = $env:STEAM_USERNAME
	$config = $env:STEAM_CONFIG_VDF
	$env:STEAM_USERNAME = $env:STEAM_CONFIG_VDF = $null
	if ($env:GITHUB_REF -cne 'refs/heads/1.4.4' -or $env:GITHUB_EVENT_NAME -cne 'workflow_dispatch') {
		throw 'Steam credentials require a dispatch on 1.4.4.'
	}
	if ($username -notmatch '\A[a-zA-Z0-9_]{2,64}\z' -or $username -eq 'anonymous' -or !$config) {
		throw 'Steam credentials missing or invalid.'
	}
	@{ Username = $username; Config = [Convert]::FromBase64String($config) }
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

function Invoke-AuthenticatedSteam([string]$Client, [string]$Command, [hashtable]$Session) {
	if (!$Session) { throw 'Steam session required.' }
	$null = [IO.Directory]::CreateDirectory("$Client/config")
	$auth = "$Client/config/config.vdf"
	try {
		[IO.File]::WriteAllBytes($auth, $Session.Config)
		Invoke-SteamClient $Client "+@ShutdownOnFailedCommand 1 +@NoPromptForPassword 1 +login $($Session.Username) $Command +quit"
	}
	finally { [IO.File]::Delete($auth) }
}

function Assert-SteamUploadResult([string]$Log, [string]$WorkshopId) {
	# Some SteamCMD builds append "Unloading Steam API..." directly after the commit acknowledgement.
	# Acknowledgement only allows the independent download and verification stage to start.
	if ($Log -match 'Success\.\s+Published File(?: ID)?\s*:?\s*([0-9]+)\b') {
		if ($Matches[1] -ceq $WorkshopId) { return }
	}
	elseif ($Log -match '(?m)^\s*Committing update\.\.\.\s*Success\.(?=\s|Unloading Steam API|$)') {
		return
	}
	throw 'Steam did not confirm publication. Recheck online state before retrying.'
}

function Get-SteamDownload([string]$Root, [string]$WorkshopId, [hashtable]$Session) {
	# A fresh installation prevents a cached Workshop manifest satisfying a readback.
	$client = New-SteamClient $Root "client-$([guid]::NewGuid().ToString('N'))"
	$command = "+workshop_download_item 1281930 $WorkshopId validate"
	if ($Session) { $null = Invoke-AuthenticatedSteam $client $command $Session }
	else { $null = Invoke-SteamClient $client "+@ShutdownOnFailedCommand 1 +@NoPromptForPassword 1 +login anonymous $command +quit" }
	$directory = "$client/steamapps/workshop/content/1281930/$WorkshopId"
	if (!(Test-Path -LiteralPath "$directory/workshop.json" -PathType Leaf)) { throw 'Steam download incomplete.' }
	$directory
}

function Confirm-SteamRelease([string]$Root, $Before, $Package, [hashtable]$Session, [int]$Attempts = 4, [int]$Delay = 30) {
	for ($i = 1; $i -le $Attempts; $i++) {
		try {
			if ($Session) {
				$download = Get-SteamDownload $Root $Package.WorkshopId $Session
				Assert-WorkshopReadback $Package $download
				return $true
			}

			# The public API and anonymous downloads can still serve the previous approved release.
			$item = Get-SteamItem $Package.WorkshopId -AllowNotFound
			if ($item -and (Test-SteamMetadata $Before $item $Package)) {
				$download = Get-SteamDownload $Root $Package.WorkshopId
				if (Test-WorkshopReadback $Package $download -AllowOlder) { return $true }
			}
			if ($i -eq $Attempts) { return $false }
		}
		catch {
			if ($i -eq $Attempts) { throw }
		}
		Write-Warning "Workshop readback $i incomplete. Retrying without another upload."
		Start-Sleep -Seconds $Delay
	}
}
