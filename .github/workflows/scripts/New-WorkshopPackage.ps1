#Requires -Version 7.4
[CmdletBinding()]
param(
	[Parameter(Mandatory)][string]$ModFile,
	[Parameter(Mandatory)][string]$WorkshopDirectory,
	[Parameter(Mandatory)][string]$OutputDirectory,
	[string]$Environment = 'steam-production',
	[string]$AppId = '1281930',
	[string]$WorkshopId = '2906178094',
	[string]$ModName = 'Everglow',
	[string]$SourceDirectory,
	[switch]$DryRun
)
$ErrorActionPreference = 'Stop'
. "$PSScriptRoot/Workshop.ps1"

Assert-WorkshopTarget $AppId $WorkshopId $ModName $Environment
$mod = Read-TModMetadata $ModFile
if ($mod.Name -cne $ModName) { throw 'Wrong mod for this Workshop item.' }
$files = Get-WorkshopFiles $WorkshopDirectory $WorkshopId $ModName
$modHash = Get-FileSha256 $ModFile
$plan = Get-WorkshopPlan $WorkshopDirectory $files $mod $modHash
if (!$SourceDirectory) {
	if (!$DryRun) { throw 'Release source directory required.' }
	$SourceDirectory = "$PSScriptRoot/../../../Sources/Everglow"
}
$description = Get-Content -LiteralPath "$SourceDirectory/description_workshop.txt" -Raw
if ([string]::IsNullOrWhiteSpace($description) -or [Text.Encoding]::UTF8.GetByteCount($description) -ge 8000) {
	throw 'Missing or oversized Steam description_workshop.txt.'
}
$notes = Get-Content -LiteralPath "$SourceDirectory/changelog.txt" -Raw
if ([string]::IsNullOrWhiteSpace($notes) -or [Text.Encoding]::UTF8.GetByteCount($notes) -ge 8000) {
	throw 'Missing or oversized Steam changelog.txt.'
}
$icon = [IO.File]::ReadAllBytes("$SourceDirectory/icon_workshop.png")
if ($icon.Length -le 8 -or $icon.Length -ge 1MB -or [Convert]::ToHexString($icon, 0, 8) -cne '89504E470D0A1A0A') {
	throw 'Expected icon_workshop.png to be a PNG under 1 MiB.'
}

# Always build a clean output, including in dry runs. Nothing here starts SteamCMD.
$root = (New-Item -ItemType Directory -Path $OutputDirectory).FullName
$content = (New-Item -ItemType Directory -Path "$root/Workshop").FullName
foreach ($path in $files.Keys) {
	if ($path -ceq $plan.Target) { continue }
	$null = [IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName("$content/$path"))
	Copy-Item -LiteralPath "$WorkshopDirectory/$path" -Destination "$content/$path"
}
$null = [IO.Directory]::CreateDirectory("$content/$($mod.Channel)")
Copy-Item -LiteralPath $ModFile -Destination "$content/$($plan.Target)"
$oldHash = $files[$plan.Target]
$files[$plan.Target] = $modHash
Assert-WorkshopFiles $files (Get-WorkshopFiles $content $WorkshopId $ModName)

# The preview is uploaded separately from the downloadable mod files.
$preview = "$root/icon_workshop.png"
[IO.File]::WriteAllBytes($preview, $icon)
$vdf = ConvertTo-WorkshopVdf ([ordered]@{
	appid = $AppId
	publishedfileid = $WorkshopId
	contentfolder = $content.Replace('\', '/')
	previewfile = $preview.Replace('\', '/')
	changenote = $notes
	description = $description
})
[IO.File]::WriteAllText("$root/publish.vdf", $vdf)
$report = [ordered]@{
	DryRun = [bool]$DryRun
	WorkshopId = $WorkshopId
	ModName = $ModName
	Target = $plan.Target
	PreviousVersion = $plan.Previous
	Version = $mod.Version.ToString()
	TmlVersion = $mod.TmlVersion.ToString()
	PreviousSha256 = $oldHash
	Sha256 = $modHash
	AlreadyPublished = $plan.AlreadyPublished
	DescriptionSha256 = Get-WorkshopDescriptionHash $description
	PreviewSha256 = Get-FileSha256 $preview
	VdfSha256 = Get-FileSha256 "$root/publish.vdf"
	Files = $files
}
$report | ConvertTo-Json | Set-Content -LiteralPath "$root/report.json"
[pscustomobject]$report
