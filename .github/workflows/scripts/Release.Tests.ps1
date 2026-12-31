#Requires -Version 7.4
# Offline integration tests. Test-CiChecks.ps1 runs this in a dedicated process.
$ErrorActionPreference = 'Stop'
. "$PSScriptRoot/Steam.ps1"
$root = Join-Path ([IO.Path]::GetTempPath()) ('everglow-release-' + [guid]::NewGuid().ToString('N'))
$null = New-Item -ItemType Directory -Path "$root/input","$root/current/2026.9","$root/current/2026.10","$root/current/2026.11"

function Assert-Blocked([string]$Expected, [scriptblock]$Action) {
	try { $null = & $Action }
	catch {
		if ($_.Exception.Message -match 'offline_user|private_marker') { throw 'Diagnostic exposed a mock credential or raw Steam output.' }
		if ($_.Exception.Message -notmatch $Expected) { throw }
		Write-Host "PASS: blocked $Expected"
		return
	}
	throw "Expected rejection: $Expected"
}

function Write-TestMod([string]$Path, [string]$Version, [string]$Tml, [string]$Name = 'Everglow', [string]$Dependency = 'ModLiquidLib') {
	$info = [IO.BinaryWriter]::new([IO.MemoryStream]::new())
	foreach ($s in 'modReferences','SubworldLibrary',$Dependency,'','author','Test','version',$Version,'') { $info.Write([string]$s) }
	$bytes = $info.BaseStream.ToArray()
	$info.Dispose()
	$data = [IO.BinaryWriter]::new([IO.MemoryStream]::new())
	$data.Write($Name)
	$data.Write($Version)
	$data.Write(1)
	$data.Write('Info')
	$data.Write($bytes.Length)
	$data.Write($bytes.Length)
	$data.Write($bytes)
	$payload = $data.BaseStream.ToArray()
	$data.Dispose()
	$writer = [IO.BinaryWriter]::new([IO.File]::Create($Path))
	try {
		$writer.Write([Text.Encoding]::ASCII.GetBytes('TMOD'))
		$writer.Write($Tml)
		$writer.Write([Security.Cryptography.SHA1]::HashData($payload))
		$writer.Write([byte[]]::new(256))
		$writer.Write($payload.Length)
		$writer.Write($payload)
	}
	finally { $writer.Dispose() }
}

$tag = 'v0.9.1'
$commit = 'a' * 40
$build = "$root/build.txt"
@('version = 0.9.1','modReferences = SubworldLibrary,ModLiquidLib') | Set-Content $build
foreach ($invalid in 'dev','0.9.1','V0.9.1','v01.2.3','v0.9','v0.9.1.1','v0.9.1-rc.1','v0.9.1-beta.1','v0.9.1.1-beta.1','v0.9.1/evil') {
	Assert-Blocked 'Expected vX' { Get-ReleaseVersion $invalid }
}
if ((Get-ReleaseVersion 'v10.20.30') -ne [version]'10.20.30') { throw 'Invalid release version.' }
Assert-Blocked 'v0.9.2.*build.txt.*0.9.1' { Get-ReleaseBuild 'v0.9.2' $build }

$changelog = "$root/changelog.txt"
$template = "## 中文更新日志`n`n## English Changelog`n"
if ((Get-ReleaseDraft $tag $changelog).Body -cne $template) { throw 'Missing changelog needs a template.' }
@(
	'v0.9.10 - Different version'
	' - Not this one'
	'v0.9.1 - Yggdrasil Town (Preview)'
	''
	'## 中文更新日志'
	' - 修复任务提示'
	''
	'## English Changelog'
	' - Fixed the `quest` hint'
	''
	'v0.9.0 - Previous'
	' - First preview'
) -join "`r`n" | Set-Content -LiteralPath $changelog -NoNewline
$draft = Get-ReleaseDraft $tag $changelog
if ($draft.Title -cne 'v0.9.1 - Yggdrasil Town (Preview)' -or
	$draft.Body -cne "## 中文更新日志`n- 修复任务提示`n`n## English Changelog`n- Fixed the ``quest`` hint") {
	throw 'Incorrect draft title, version boundary or Markdown.'
}
if ((Get-ReleaseDraft 'v0.9.0' $changelog).Body -cne '- First preview') { throw 'Last entry was lost.' }
$fallback = Get-ReleaseDraft 'v0.9.2' $changelog
if ($fallback.Title -cne 'Everglow v0.9.2' -or $fallback.Body -cne $template) { throw 'Incorrect fallback draft.' }
Add-Content -LiteralPath $changelog -Value "`nv0.9.1 - Duplicate"
Assert-Blocked 'Duplicate changelog' { Get-ReleaseDraft $tag $changelog }
Set-Content -LiteralPath $changelog -Value "v0.9.1`n`nv0.9.0 - Previous`n - First preview"
if ((Get-ReleaseDraft $tag $changelog).Body -cne $template) { throw 'Empty entry needs a template.' }
Write-Host 'PASS: draft title, changelog version boundaries, Markdown and fallback template'

$mod = "$root/input/Everglow.tmod"
foreach ($bad in @(@('0.9.2','Everglow','ModLiquidLib','version'),@('0.9.1','Impostor','ModLiquidLib','internal name'),@('0.9.1','Everglow','Other','dependencies'))) {
	Write-TestMod $mod $bad[0] '2026.10.3.1' $bad[1] $bad[2]
	Assert-Blocked "Packaged mod $($bad[3])" { Get-ReleaseManifest $tag $commit 123 $mod $build }
}
Write-TestMod $mod '0.9.1' '2026.10.3.1'
$manifest = Get-ReleaseManifest $tag $commit 123 $mod $build
$manifest | ConvertTo-Json | Set-Content "$root/input/release-manifest.json"
"$($manifest.sha256)  Everglow.tmod" | Set-Content "$mod.sha256"
Copy-Item -LiteralPath $build -Destination "$root/input"
$null = Get-VerifiedReleaseManifest "$root/input" $tag $commit
Assert-Blocked 'manifest mismatch' { Get-VerifiedReleaseManifest "$root/input" $tag ('b' * 40) }
Write-TestMod $mod '0.9.1' '2026.10.3.2'
Assert-Blocked 'manifest mismatch' { Get-VerifiedReleaseManifest "$root/input" $tag $commit }
$bytes = [IO.File]::ReadAllBytes($mod)
$bytes[-1] = 12
[IO.File]::WriteAllBytes($mod, $bytes)
Assert-Blocked 'Corrupt TMOD' { Read-TModMetadata $mod }
[IO.File]::WriteAllBytes($mod, $bytes[0..($bytes.Length - 2)])
Assert-Blocked 'data length' { Read-TModMetadata $mod }
Write-TestMod $mod '0.9.1' '2026.10.3.1'

$env:GITHUB_REPOSITORY = 'example/Everglow'
$env:STEAM_APP_ID = '1281930'
$env:STEAM_WORKSHOP_ID = '2906178094'
$env:GITHUB_REF = 'refs/heads/1.4.4'
$env:GITHUB_EVENT_NAME = 'workflow_dispatch'
$scenario = 'ok'
# Never use a real GitHub account. Exercise both lightweight and annotated tags.
$english = '[h1]Workshop "title"[/h1]'
$fullNotes = @('v0.9.1','## 中文 "test" \path','','v0.9.0',' - First preview') -join [char]10
[IO.File]::WriteAllText($changelog, $fullNotes)
[IO.File]::WriteAllText("$root/description_workshop.txt", $english)
Copy-Item -LiteralPath "$PSScriptRoot/../../../Sources/Everglow/icon_workshop.png" -Destination $root
$fixture = @{ Root = $root; Commit = $commit; Tag = $tag }
function gh {
	$global:LASTEXITCODE = 0
	$command = $args -join ' '
	switch -Wildcard ($command) {
		'api */git/ref/tags/*' {
			if ($scenario -eq 'annotated') { return '{"object":{"type":"tag","sha":"test"}}' }
			return (@{object = @{ type = 'commit'; sha = $fixture.Commit }} | ConvertTo-Json)
		}
		'api */git/tags/*' { return (@{object = @{ type = 'commit'; sha = $fixture.Commit }} | ConvertTo-Json) }
		'api */compare/*' { if ($scenario -eq 'diverged') { return 'diverged' }; return 'ahead' }
		'api */releases?*' { if ($scenario -eq 'duplicate') { return $fixture.Tag }; return }
		'release view *' {
			if ($args.Count -ne 5 -or $args[3] -cne '--json' -or $args[4] -isnot [string] -or
				$args[4] -cne 'tagName,isDraft,isPrerelease') { throw 'Expected a single comma-separated --json argument.' }
			return (@{tagName = $fixture.Tag; isDraft = ($scenario -eq 'draft'); isPrerelease = ($scenario -eq 'prerelease')} | ConvertTo-Json)
		}
		'release download *' {
			if ($args[3] -ne '--dir') { throw 'Missing download destination.' }
			for ($i = 5; $i -lt $args.Count; $i += 2) {
				if ($args[$i] -ne '--pattern') { throw 'Missing asset pattern.' }
				Copy-Item -LiteralPath "$($fixture.Root)/input/$($args[$i+1])" -Destination $args[4]
			}
			return
		}
		'attestation verify *' {
			if ($command -notlike '*--signer-workflow example/Everglow/.github/workflows/publish-tmod.yml --source-ref refs/tags/v0.9.1 --source-digest *') { throw 'Unbound attestation.' }
			if ($scenario -eq 'forged') { $global:LASTEXITCODE = 1 }
			return
		}
		'api */actions/runs/123' {
			$run = @{head_sha = $fixture.Commit; event = 'push'; conclusion = 'success'; path = '.github/workflows/publish-tmod.yml'}
			if ($run.ContainsKey($scenario)) { $run[$scenario] = 'wrong' }
			return ($run | ConvertTo-Json)
		}
		'api */contents/*' {
			if ($args[1] -cnotmatch '/contents/Sources/Everglow/(build\.txt|changelog\.txt|description_workshop\.txt|icon_workshop\.png)\?ref=([a-f0-9]+)$' -or
				$Matches[2] -cne $fixture.Commit) { throw 'Unexpected release file or commit.' }
			return [Convert]::ToBase64String([IO.File]::ReadAllBytes("$($fixture.Root)/$($Matches[1])"))
		}
		default { throw "Unexpected GitHub command: $command" }
	}
}
$scenario = 'annotated'
if ((Get-VerifiedReleaseCommit $tag $commit -NewRelease) -cne $commit) { throw 'Wrong annotated tag commit.' }
Assert-Blocked 'tag moved' { Get-VerifiedReleaseCommit $tag ('b' * 40) }
$scenario = 'diverged'
Assert-Blocked 'ancestor' { Get-VerifiedReleaseCommit $tag $commit }
$scenario = 'duplicate'
Assert-Blocked 'already exists' { Get-VerifiedReleaseCommit $tag $commit -NewRelease }
$scenario = 'prerelease'
Assert-Blocked 'is a prerelease' { & "$PSScriptRoot/Get-WorkshopRelease.ps1" $tag "$root/prerelease" steam-production Everglow }
$scenario = 'draft'
Assert-Blocked 'still a draft' { Get-PublishedReleaseCommit $tag $commit }
foreach ($invalid in 'v0.9.1.1','v0.9.1-beta.1') {
	Assert-Blocked 'Expected vX' { & "$PSScriptRoot/Get-WorkshopRelease.ps1" $invalid "$root/invalid" steam-production Everglow }
}
Assert-Blocked 'tag moved' { & "$PSScriptRoot/Get-WorkshopRelease.ps1" $tag "$root/moved" steam-production Everglow ('b' * 40) }
$scenario = 'forged'
Assert-Blocked 'gh attestation verify release-manifest.json .*exit 1' { & "$PSScriptRoot/Get-WorkshopRelease.ps1" $tag "$root/forged" steam-production Everglow }
$runErrors = @{ conclusion = 'conclusion'; head_sha = 'did not build'; event = 'push event'; path = 'publish-tmod.yml' }
foreach ($scenario in $runErrors.Keys) {
	Assert-Blocked "run 123.*$($runErrors[$scenario])" { & "$PSScriptRoot/Get-WorkshopRelease.ps1" $tag "$root/$scenario" steam-production Everglow }
}
$scenario = 'ok'
Write-TestMod "$root/input/TestMod.tmod" '0.9.1' '2026.10.3.1' 'TestMod'
$env:STEAM_WORKSHOP_ID = '123'
$env:STEAM_TEST_SHA256 = '0' * 64
Assert-Blocked 'approved hash mismatch' { & "$PSScriptRoot/Get-WorkshopRelease.ps1" $tag "$root/unapproved" steam-testing TestMod }
$env:STEAM_TEST_SHA256 = Get-FileSha256 "$root/input/TestMod.tmod"
& "$PSScriptRoot/Get-WorkshopRelease.ps1" $tag "$root/testing" steam-testing TestMod
$env:STEAM_WORKSHOP_ID = '2906178094'
& "$PSScriptRoot/Get-WorkshopRelease.ps1" $tag "$root/Release" steam-production Everglow
if (Test-Path "$root/Release/TestMod.tmod") { throw 'Production downloaded a test attachment.' }

$current = "$root/current"
'{"WorkshopPublishedVersion":1,"ContentType":"Mod","SteamEntryId":2906178094,"Tags":["Chinese"],"Publicity":2}' | Set-Content "$current/workshop.json"
Write-TestMod "$current/2026.9/Everglow.tmod" '0.8.9' '2026.9.1.2'
Write-TestMod "$current/2026.10/Everglow.tmod" '0.9.0' '2026.10.0.1'
Write-TestMod "$current/2026.11/Everglow.tmod" '0.9.1' '2026.11.1.2'
$before = [pscustomobject]@{
	Description = "[quote=GithubActions(Don't Modify)]Version Summary 2026.10:0.9.0[/quote]原介绍"
	Title = 'Test'; Visibility = 2; Preview = 'https://images.steamusercontent.com/old'
}
$params = @{
	ModFile = $mod; WorkshopDirectory = $current; OutputDirectory = "$root/pkg"; DryRun = $true
	SourceDirectory = "$root/Release"
}
$package = & "$PSScriptRoot/New-WorkshopPackage.ps1" @params
Assert-WorkshopPackage $package "$root/pkg/Workshop"
$wrongHash = $package.PSObject.Copy()
$wrongHash.Sha256 = '0' * 64
Assert-Blocked 'Package hash mismatch' { Assert-WorkshopPackage $wrongHash "$root/pkg/Workshop" }
if ($package.AlreadyPublished -or $package.PreviousVersion -ne '0.9.0' -or $package.Files.Count -ne 4) { throw 'Unexpected plan.' }
$vdf = Get-Content "$root/pkg/publish.vdf" -Raw
if (!$vdf.Contains('"description" "[h1]Workshop \"title\"[/h1]"') -or
	$vdf -match 'Version Summary|原介绍|"(visibility|title|tags|language)"') {
	throw 'Unexpected Workshop description or metadata.'
}
$expectedNotes = @('"changenote" "v0.9.1','## 中文 \"test\" \\path','','v0.9.0',' - First preview"') -join [char]10
if (!$vdf.Contains($expectedNotes)) { throw 'Expected the complete, unformatted changelog.' }
$preview = (Get-Item -LiteralPath "$root/pkg/icon_workshop.png").FullName.Replace('\', '/')
if (!$vdf.Contains('"previewfile" "' + $preview + '"') -or $package.PreviewSha256 -ne (Get-FileHash "$root/icon_workshop.png").Hash) {
	throw 'Wrong Workshop preview.'
}
Write-Host 'PASS: tagged English description, full changelog, and separate Workshop icon'
$badSource = $params.Clone()
$badSource.SourceDirectory = $root
$badSource.OutputDirectory = "$root/invalid-package"
[IO.File]::WriteAllText("$root/description_workshop.txt", '  ')
Assert-Blocked 'description_workshop.txt is empty' { & "$PSScriptRoot/New-WorkshopPackage.ps1" @badSource }
[IO.File]::WriteAllText("$root/description_workshop.txt", ('界' * 2667))
Assert-Blocked 'description_workshop.txt is 8001 UTF-8 bytes' { & "$PSScriptRoot/New-WorkshopPackage.ps1" @badSource }
[IO.File]::WriteAllText("$root/description_workshop.txt", $english)
[IO.File]::WriteAllText($changelog, ('x' * 8000))
Assert-Blocked 'changelog.txt is 8000 UTF-8 bytes' { & "$PSScriptRoot/New-WorkshopPackage.ps1" @badSource }
[IO.File]::WriteAllText($changelog, $fullNotes)
Set-Content -LiteralPath "$root/icon_workshop.png" -Value 'not PNG'
Assert-Blocked 'Expected icon_workshop.png' { & "$PSScriptRoot/New-WorkshopPackage.ps1" @badSource }
$params.OutputDirectory = "$root/retry"
$params.WorkshopDirectory = "$root/pkg/Workshop"
if (!(& "$PSScriptRoot/New-WorkshopPackage.ps1" @params).AlreadyPublished) { throw 'Retry is not idempotent.' }
Assert-Blocked 'Workshop file mismatch' { Assert-WorkshopPackage $package $current }
Assert-Blocked 'workshop.json SteamEntryId.*123' { Get-WorkshopFiles $current 123 Everglow }
Assert-Blocked 'Testing requires' { Assert-WorkshopTarget 1281930 2906178094 TestMod steam-testing }
Assert-Blocked 'Testing requires' { Assert-WorkshopTarget 1281930 123 Everglow steam-testing }
Assert-Blocked 'production item' { Assert-WorkshopTarget 1281930 123 Everglow steam-production }
Assert-Blocked 'STEAM_APP_ID.*1281930' { Assert-WorkshopTarget 480 2906178094 Everglow steam-production }
Assert-Blocked 'STEAM_WORKSHOP_ID' { Assert-WorkshopTarget 1281930 '' Everglow steam-production }
Assert-Blocked 'STEAM_TEST_MOD' { Assert-WorkshopTarget 1281930 123 '' steam-testing }
Assert-Blocked 'Control character' { ConvertTo-WorkshopVdf @{changenote = [string][char]0} }
'forbidden' | Set-Content "$root/retry/Workshop/config.vdf"
Assert-Blocked 'Unexpected file' { Get-WorkshopFiles "$root/retry/Workshop" 2906178094 Everglow }
$files = Get-WorkshopFiles $current 2906178094 Everglow
Write-TestMod $mod '0.9.0' '2026.10.3.1'
Assert-Blocked 'must exceed' { Get-WorkshopPlan $current $files (Read-TModMetadata $mod) (Get-FileSha256 $mod) }
Write-TestMod $mod '0.9.2' '2026.10.3.1'
Assert-Blocked 'future release' { Get-WorkshopPlan $current $files (Read-TModMetadata $mod) (Get-FileSha256 $mod) }

if (!(Test-SteamUploadRequired $false $false)) { throw 'New release blocked.' }
if ((Test-SteamUploadRequired $false $true) -or (Test-SteamUploadRequired $true $false)) { throw 'Duplicate or dry run upload.' }
$env:GITHUB_REF = 'refs/pull/42/merge'
Assert-Blocked 'dispatch' { Test-SteamUploadRequired $false $false }
$env:GITHUB_REF = 'refs/heads/1.4.4'
$env:GITHUB_EVENT_NAME = 'push'
Assert-Blocked 'dispatch' { Test-SteamUploadRequired $false $false }
$env:GITHUB_EVENT_NAME = 'workflow_dispatch'

# SteamCMD may only report a successful commit, without printing the item ID again.
$itemId = '2906178094'
$success = "Success. Published File ID: $itemId"
$commitOk = 'Committing update...Success.Unloading Steam API...OK'
Assert-SteamResult "Success. Published File $itemId" 0 Upload $itemId
Assert-SteamResult $success 0 Upload $itemId
Assert-SteamResult "Steam Guard enabled`n$success" 0 Upload $itemId
Assert-Blocked 'Steam Guard code' { Assert-SteamResult 'Steam Guard code: private_marker' 5 Upload $itemId }
Assert-SteamResult "Uploading content...`n$commitOk" 0 Upload $itemId
Assert-Blocked 'different item .*29061780940' { Assert-SteamResult "Success. Published File 29061780940" 0 Upload $itemId }
$other = 'Success. Published File 123'
foreach ($reply in "$other`n$commitOk","$success`n$other","$other`n$success") {
	Assert-Blocked 'different item .*123' { Assert-SteamResult $reply 0 Upload $itemId }
}
Assert-Blocked 'commit failure' { Assert-SteamResult "Committing update...FAILED`n$commitOk" 0 Upload $itemId }
Assert-Blocked 'Anonymous login failed .*Logon Failure' { Assert-SteamResult 'Logon Failure' 1 Download $itemId }
Assert-Blocked 'without a recognized reason' { Assert-SteamResult "$commitOk`nERROR: private_marker" 0 Upload $itemId }
Assert-Blocked 'Download.*2906178094.*exit 5.*timeout' { Assert-SteamResult 'ERROR! Download failed (Timeout).' 5 Download $itemId }
$failures = @{
	'License expired' = 'expired.*STEAM_CONFIG_VDF'
	'Invalid Password' = 'Invalid Password.*STEAM_USERNAME'
	'Steam Guard' = 'Steam Guard.*STEAM_CONFIG_VDF'
	'Logon Failure' = 'login failed'
	'Access Denied' = 'Access denied'
	'Insufficient Privilege' = 'Insufficient Privilege'
	'Rate Limit Exceeded' = 'rate limit'
	'File Not Found' = 'File Not Found'
	'No Connection' = 'connection failed'
	'private_marker' = 'without a recognized reason'
}
foreach ($reason in $failures.Keys) {
	Assert-Blocked "Upload.*2906178094.*exit 1.*$($failures[$reason])" {
		Assert-SteamResult "offline_user private_marker`nERROR! Failed ($reason)" 1 Upload $itemId
	}
}

# Only preparation and upload may contact Steam. An upload must end on the SteamCMD result.
$env:GITHUB_OUTPUT = "$root/outputs.txt"
$env:GITHUB_STEP_SUMMARY = "$root/summary.md"
$sim = @{ Attempts = 0; Description = $before.Description; Source = $current; Preview = $before.Preview; ExitCode = 0; Reply = $commitOk; Result = 1 }
function Invoke-WebRequest {
	param($Uri, $OutFile, $TimeoutSec)
	if (!$OutFile -or $sim.Attempts) { throw 'Unexpected HTTP request after preparation.' }
}
function Expand-Archive { }
function Invoke-RestMethod {
	if ($sim.Attempts) { throw 'Unexpected metadata request after submission.' }
	@{response = @{publishedfiledetails = @(@{
		publishedfileid = '2906178094'; consumer_app_id = 1281930; result = $sim.Result; title = 'Test'; visibility = 2
		description = $sim.Description; time_updated = 123; preview_url = $sim.Preview
	})}}
}
function Start-Process {
	param($FilePath,$ArgumentList,$WorkingDirectory,$WindowStyle,[switch]$Wait,[switch]$PassThru,$RedirectStandardOutput,$RedirectStandardError)
	'' | Set-Content $RedirectStandardError
	if ($ArgumentList -like '*workshop_download_item*') {
		if ($sim.Attempts) { throw 'Unexpected download after submission.' }
		if ($ArgumentList -notlike '*+login anonymous *' -or $env:STEAM_USERNAME -or $env:STEAM_CONFIG_VDF) { throw 'Expected anonymous download.' }
		$parent = New-Item -ItemType Directory "$WorkingDirectory/steamapps/workshop/content/1281930"
		Copy-Item -LiteralPath $sim.Source -Destination "$($parent.FullName)/2906178094" -Recurse
		'downloaded' | Set-Content $RedirectStandardOutput
	}
	elseif ($ArgumentList -like '*workshop_build_item*') {
		if ($env:STEAM_CONFIG_VDF -or $env:STEAM_USERNAME -or !(Test-Path "$WorkingDirectory/config/config.vdf")) { throw 'Credential isolation failed.' }
		$sim.Reply | Set-Content $RedirectStandardOutput
		$sim.Attempts++
		return [pscustomobject]@{ ExitCode = $sim.ExitCode }
	}
	elseif ($ArgumentList -ne '+quit') { throw 'Unexpected SteamCMD command.' }
	[pscustomobject]@{ ExitCode = 0 }
}
$stage = @{ Root = $root; Environment = 'steam-production'; ModName = 'Everglow' }
$publisher = "$PSScriptRoot/Publish-WorkshopItem.ps1"
$dry = $stage.Clone()
$dry.Root = "$root/dry"
$null = New-Item -ItemType Directory $dry.Root
Copy-Item -LiteralPath "$root/Release" -Destination $dry.Root -Recurse
& $publisher @dry -Stage Prepare -DryRun
if ('upload=false' -notin (Get-Content $env:GITHUB_OUTPUT) -or (Test-Path "$root/dry/upload-client")) {
	throw 'Dry run prepared an upload.'
}
Assert-Blocked 'Upload disabled' { & $publisher @dry -Stage Upload }
if ($sim.Attempts -ne 0) { throw 'Dry run uploaded content.' }
$stale = $stage.Clone()
$stale.Root = "$root/stale"
$null = New-Item -ItemType Directory $stale.Root
Copy-Item -LiteralPath "$root/Release" -Destination $stale.Root -Recurse
$sim.Description = $before.Description.Replace('0.9.0', '0.9.2')
Assert-Blocked 'newer version' { & $publisher @stale -Stage Prepare }
$sim.Description = 'Previous English description'
& $publisher @stage -Stage Prepare
if ('upload=true' -notin (Get-Content $env:GITHUB_OUTPUT)) { throw 'Simulated upload was not prepared.' }
function Invoke-TestUpload([string]$Username = 'offline_user', [string]$Config = 'b2ZmbGluZQ==') {
	$sim.Attempts = 0
	$env:STEAM_USERNAME = $Username
	$env:STEAM_CONFIG_VDF = $Config
	& $publisher @stage -Stage Upload
}
Assert-Blocked 'Missing STEAM_USERNAME' { Invoke-TestUpload -Username '' }
Assert-Blocked 'Invalid STEAM_USERNAME' { Invoke-TestUpload -Username 'offline_user!' }
Assert-Blocked 'Missing STEAM_CONFIG_VDF' { Invoke-TestUpload -Config '' }
Assert-Blocked 'STEAM_CONFIG_VDF.*Base64' { Invoke-TestUpload -Config 'private_marker' }
$sim.Result = 9
Assert-Blocked 'item 2906178094.*Steam result 9' { Invoke-TestUpload }
$sim.Result = 1
$sim.Description = 'changed'
Assert-Blocked 'changed during preparation .*Description' { Invoke-TestUpload }
$sim.Description = 'Previous English description'
foreach ($file in 'publish.vdf','icon_workshop.png') {
	$path = "$root/Publish/$file"
	$original = [IO.File]::ReadAllBytes($path)
	Set-Content -LiteralPath $path -Value 'changed'
	$expected = if ($file -eq 'publish.vdf') { 'VDF changed' } else { 'preview changed' }
	Assert-Blocked $expected { Invoke-TestUpload }
	[IO.File]::WriteAllBytes($path, $original)
}
$sim.ExitCode = 1
Assert-Blocked 'Upload.*exit 1.*Nonzero exit' { Invoke-TestUpload }
$sim.ExitCode = 0
$sim.Reply = 'Success.'
Assert-Blocked 'did not confirm' { Invoke-TestUpload }
$sim.Reply = 'Committing update...FAILED'
Assert-Blocked 'commit failure' { Invoke-TestUpload }
if (Test-Path "$root/upload-client/config/config.vdf") { throw 'Session retained after failure.' }
$sim.Reply = $commitOk
Invoke-TestUpload
if ($sim.Attempts -ne 1 -or !(Select-String -Path $env:GITHUB_STEP_SUMMARY -SimpleMatch 'SteamCMD confirmed submission')) {
	throw 'SteamCMD success was not recorded.'
}
if (Test-Path "$root/upload-client/config/config.vdf") { throw 'Session retained after success.' }
Write-Host 'PASS: only SteamCMD exit code and acknowledgement determine submission success'

# A later run skips an identical package without opening the upload session.
$sim.Attempts = 0
$sim.Source = "$root/Publish/Workshop"
$stage.Root = "$root/second"
$null = New-Item -ItemType Directory $stage.Root
Copy-Item -LiteralPath "$root/Release" -Destination $stage.Root -Recurse
& $publisher @stage -Stage Prepare
if ((Get-Content $env:GITHUB_OUTPUT -Tail 1) -cne 'upload=false') { throw 'Duplicate upload scheduled.' }
Assert-Blocked 'Upload disabled' { & $publisher @stage -Stage Upload }

function Start-Process { [pscustomobject]@{ ExitCode = 0 } }
$success | Set-Content "$root/out.log"
'ERROR: private_marker (Access Denied)' | Set-Content "$root/error.log"
Assert-Blocked 'Upload.*exit 0.*Access denied' { Invoke-SteamClient $root 'mock' Upload $itemId }
Write-Host 'PASS: release provenance, Workshop dry run, version checks and upload policy'
