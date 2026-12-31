#Requires -Version 7.4
# Offline integration tests. Test-CiChecks.ps1 runs this in a dedicated process.
$ErrorActionPreference = 'Stop'
. "$PSScriptRoot/Steam.ps1"
$root = Join-Path ([IO.Path]::GetTempPath()) ('everglow-release-' + [guid]::NewGuid().ToString('N'))
$null = New-Item -ItemType Directory -Path "$root/input","$root/current/2026.9","$root/current/2026.10","$root/current/2026.11"

function Assert-Blocked([string]$Expected, [scriptblock]$Action) {
	try { $null = & $Action }
	catch {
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
Assert-Blocked 'build.txt' { Get-ReleaseBuild 'v0.9.2' $build }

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
foreach ($bad in @(@('0.9.2','Everglow','ModLiquidLib'),@('0.9.1','Impostor','ModLiquidLib'),@('0.9.1','Everglow','Other'))) {
	Write-TestMod $mod $bad[0] '2026.10.3.1' $bad[1] $bad[2]
	Assert-Blocked 'Packaged mod' { Get-ReleaseManifest $tag $commit 123 $mod $build }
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
		'api */actions/runs/123' { return (@{head_sha = $fixture.Commit; event = 'push'; conclusion = 'success'; path = '.github/workflows/publish-tmod.yml'} | ConvertTo-Json) }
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
Assert-Blocked 'published stable' { & "$PSScriptRoot/Get-WorkshopRelease.ps1" $tag "$root/prerelease" steam-production Everglow }
$scenario = 'draft'
Assert-Blocked 'published stable' { Get-PublishedReleaseCommit $tag $commit }
foreach ($invalid in 'v0.9.1.1','v0.9.1-beta.1') {
	Assert-Blocked 'Expected vX' { & "$PSScriptRoot/Get-WorkshopRelease.ps1" $invalid "$root/invalid" steam-production Everglow }
}
Assert-Blocked 'tag moved' { & "$PSScriptRoot/Get-WorkshopRelease.ps1" $tag "$root/moved" steam-production Everglow ('b' * 40) }
$scenario = 'forged'
Assert-Blocked 'GitHub CLI failed' { & "$PSScriptRoot/Get-WorkshopRelease.ps1" $tag "$root/forged" steam-production Everglow }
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
Assert-WorkshopReadback $package "$root/pkg/Workshop"
$wrongHash = $package.PSObject.Copy()
$wrongHash.Sha256 = '0' * 64
Assert-Blocked 'Readback hash mismatch' { Assert-WorkshopReadback $wrongHash "$root/pkg/Workshop" }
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
foreach ($invalid in '   ',('界' * 2667)) {
	[IO.File]::WriteAllText("$root/description_workshop.txt", $invalid)
	Assert-Blocked 'oversized Steam description_workshop' { & "$PSScriptRoot/New-WorkshopPackage.ps1" @badSource }
}
[IO.File]::WriteAllText("$root/description_workshop.txt", $english)
Set-Content -LiteralPath $changelog -Value ('x' * 8000)
Assert-Blocked 'oversized Steam changelog' { & "$PSScriptRoot/New-WorkshopPackage.ps1" @badSource }
[IO.File]::WriteAllText($changelog, $fullNotes)
Set-Content -LiteralPath "$root/icon_workshop.png" -Value 'not PNG'
Assert-Blocked 'Expected icon_workshop.png' { & "$PSScriptRoot/New-WorkshopPackage.ps1" @badSource }
$params.OutputDirectory = "$root/retry"
$params.WorkshopDirectory = "$root/pkg/Workshop"
if (!(& "$PSScriptRoot/New-WorkshopPackage.ps1" @params).AlreadyPublished) { throw 'Retry is not idempotent.' }
Assert-Blocked 'Workshop file mismatch' { Assert-WorkshopReadback $package $current }
if (Test-WorkshopReadback $package $current -AllowOlder) { throw 'Old public package accepted.' }
$mismatch = "$root/mismatch"
Copy-Item -LiteralPath "$root/pkg/Workshop" -Destination $mismatch -Recurse
Write-TestMod "$mismatch/$($package.Target)" '0.9.1' '2026.10.3.2'
Assert-Blocked 'Unexpected public Workshop build' { Test-WorkshopReadback $package $mismatch -AllowOlder }
Write-TestMod "$mismatch/$($package.Target)" '0.9.0' '2026.10.3.1'
Write-TestMod "$mismatch/2026.9/Everglow.tmod" '0.8.8' '2026.9.1.2'
Assert-Blocked 'Workshop file mismatch' { Test-WorkshopReadback $package $mismatch -AllowOlder }
Assert-Blocked 'identity' { Get-WorkshopFiles $current 123 Everglow }
Assert-Blocked 'Testing requires' { Assert-WorkshopTarget 1281930 2906178094 TestMod steam-testing }
Assert-Blocked 'Testing requires' { Assert-WorkshopTarget 1281930 123 Everglow steam-testing }
Assert-Blocked 'production item' { Assert-WorkshopTarget 1281930 123 Everglow steam-production }
Assert-Blocked 'Invalid Workshop target' { Assert-WorkshopTarget 480 2906178094 Everglow steam-production }
Assert-Blocked 'Control character' { ConvertTo-WorkshopVdf @{changenote = [string][char]0} }
'forbidden' | Set-Content "$root/retry/Workshop/config.vdf"
Assert-Blocked 'Unexpected file' { Get-WorkshopFiles "$root/retry/Workshop" 2906178094 Everglow }
$files = Get-WorkshopFiles $current 2906178094 Everglow
Write-TestMod $mod '0.9.0' '2026.10.3.1'
Assert-Blocked 'must exceed' { Get-WorkshopPlan $current $files (Read-TModMetadata $mod) (Get-FileSha256 $mod) }
Write-TestMod $mod '0.9.2' '2026.10.3.1'
Assert-Blocked 'future release' { Get-WorkshopPlan $current $files (Read-TModMetadata $mod) (Get-FileSha256 $mod) }

$env:GITHUB_REF = 'refs/pull/42/merge'
Assert-Blocked 'dispatch' { Get-SteamSession }
$env:GITHUB_REF = 'refs/heads/1.4.4'
$env:GITHUB_EVENT_NAME = 'push'
Assert-Blocked 'dispatch' { Get-SteamSession }
$env:GITHUB_EVENT_NAME = 'workflow_dispatch'
Assert-Blocked 'credentials missing' { Get-SteamSession }

# SteamCMD may only report a successful commit, without printing the item ID again.
Assert-SteamUploadResult 'Success. Published File 2906178094' '2906178094'
Assert-SteamUploadResult 'Success. Published File ID: 2906178094' '2906178094'
Assert-SteamUploadResult "Uploading content...`nCommitting update...Success.Unloading Steam API...OK" '2906178094'
Assert-Blocked 'did not confirm' { Assert-SteamUploadResult 'Success.' '2906178094' }
Assert-Blocked 'did not confirm' { Assert-SteamUploadResult 'Committing update...FAILED' '2906178094' }
Assert-Blocked 'did not confirm' { Assert-SteamUploadResult 'Success. Published File 29061780940' '2906178094' }
Assert-Blocked 'did not confirm' { Assert-SteamUploadResult "Success. Published File 123`nCommitting update...Success." '2906178094' }

# Run all stages against local stand-ins for every external operation.
$env:GITHUB_OUTPUT = "$root/outputs.txt"
$env:GITHUB_STEP_SUMMARY = "$root/summary.md"
$sim = @{
	Uploaded = 0; Description = $before.Description; Root = $root; Source = $current; Preview = $before.Preview
	PublicSource = $current; AuthDownloads = 0; AnonymousDownloads = 0; Result = 1
}
function Start-Sleep { }
function Invoke-WebRequest {
	param($Uri, $OutFile, $TimeoutSec, $MaximumRedirection)
	if ($OutFile) { return }
	if ($Uri -eq 'https://images.steamusercontent.com/new') {
		return @{ Content = [IO.File]::ReadAllBytes("$($sim.Root)/Release/icon_workshop.png") }
	}
	return @{ Content = [byte[]]@(1,2,3) }
}
function Expand-Archive { }
function Invoke-RestMethod {
	@{response = @{publishedfiledetails = @(@{
		publishedfileid = '2906178094'; consumer_app_id = 1281930; result = $sim.Result; title = 'Test'; visibility = 2
		description = $sim.Description; time_updated = 123; preview_url = $sim.Preview
	})}}
}
function Start-Process {
	param($FilePath,$ArgumentList,$WorkingDirectory,$WindowStyle,[switch]$Wait,[switch]$PassThru,$RedirectStandardOutput,$RedirectStandardError)
	if ($env:STEAM_CONFIG_VDF -or $env:STEAM_USERNAME) { throw 'Child process inherited secrets.' }
	'' | Set-Content $RedirectStandardError
	if ($ArgumentList -like '*workshop_download_item*') {
		$auth = "$WorkingDirectory/config/config.vdf"
		if ($ArgumentList -like '*+login offline_user *' -and (Get-Content $auth -Raw) -ceq 'offline') {
			$sim.AuthDownloads++
			$source = $sim.Source
			if ($sim.AuthFailure) { throw 'Steam authentication failed.' }
		}
		elseif ($ArgumentList -like '*+login anonymous *' -and !(Test-Path $auth)) {
			$sim.AnonymousDownloads++
			$source = $sim.PublicSource
		}
		else { throw 'Unexpected Steam download credentials.' }
		$parent = New-Item -ItemType Directory "$WorkingDirectory/steamapps/workshop/content/1281930"
		Copy-Item -LiteralPath $source -Destination "$($parent.FullName)/2906178094" -Recurse
		'downloaded' | Set-Content $RedirectStandardOutput
	}
	elseif ($ArgumentList -like '*workshop_build_item*') {
		if ($env:STEAM_CONFIG_VDF -or $env:STEAM_USERNAME -or !(Test-Path "$WorkingDirectory/config/config.vdf")) { throw 'Credential isolation failed.' }
		$sim.Uploaded++
		$sim.Source = "$($sim.Root)/Publish/Workshop"
		$sim.Description = $english
		$sim.Preview = 'https://images.steamusercontent.com/new'
		'Committing update...Success.Unloading Steam API...OK' | Set-Content $RedirectStandardOutput
	}
	elseif ($ArgumentList -ne '+quit') { throw 'Unexpected SteamCMD command.' }
	[pscustomobject]@{ ExitCode = 0 }
}
$stage = @{ Root = $root; Environment = 'steam-production'; ModName = 'Everglow' }
$publisher = "$PSScriptRoot/Publish-WorkshopItem.ps1"
function Invoke-TestStage([string]$Name, $Parameters = $stage) {
	$env:STEAM_USERNAME = 'offline_user'
	$env:STEAM_CONFIG_VDF = [Convert]::ToBase64String([Text.Encoding]::UTF8.GetBytes('offline'))
	& $publisher @Parameters -Stage $Name
}
$dry = $stage.Clone()
$dry.Root = "$root/dry"
$null = New-Item -ItemType Directory $dry.Root
Copy-Item -LiteralPath "$root/Release" -Destination $dry.Root -Recurse
& $publisher @dry -Stage Prepare -DryRun
if ('upload=false' -notin (Get-Content $env:GITHUB_OUTPUT) -or (Test-Path "$root/dry/upload-client")) {
	throw 'Dry run prepared an upload.'
}
Assert-Blocked 'Upload disabled' { & $publisher @dry -Stage Upload }
if ($sim.Uploaded -ne 0 -or $sim.AnonymousDownloads -ne 1 -or $sim.AuthDownloads) { throw 'Dry run used credentials or uploaded content.' }
$stale = $stage.Clone()
$stale.Root = "$root/stale"
$null = New-Item -ItemType Directory $stale.Root
Copy-Item -LiteralPath "$root/Release" -Destination $stale.Root -Recurse
$sim.Description = $before.Description.Replace('0.9.0', '0.9.2')
Assert-Blocked 'newer version' { Invoke-TestStage Prepare $stale }
$sim.Description = 'Previous English description'
Invoke-TestStage Prepare
if ('upload=true' -notin (Get-Content $env:GITHUB_OUTPUT)) { throw 'Simulated upload was not prepared.' }
foreach ($file in 'publish.vdf','icon_workshop.png') {
	$path = "$root/Publish/$file"
	$original = [IO.File]::ReadAllBytes($path)
	Set-Content -LiteralPath $path -Value 'changed'
	$expected = if ($file -eq 'publish.vdf') { 'VDF changed' } else { 'preview changed' }
	Assert-Blocked $expected { Invoke-TestStage Upload }
	[IO.File]::WriteAllBytes($path, $original)
}
Invoke-TestStage Upload
if (Test-Path "$root/Publish/steam-verified.json") {
	throw 'An upload alone must not produce verification evidence.'
}
Assert-Blocked 'credentials missing' { & $publisher @stage -Stage Verify }
$sim.AuthFailure = $true
Assert-Blocked 'authentication failed' { Invoke-TestStage Verify }
$sim.AuthFailure = $false
$sim.Source = $current
Assert-Blocked 'Workshop file mismatch' { Invoke-TestStage Verify }
$sim.Source = "$root/Publish/Workshop"
if ($sim.AnonymousDownloads -ne 1) { throw 'Authenticated failure fell back to anonymous.' }
$sim.Result = 9
Invoke-TestStage Verify
if (Test-Path "$root/Publish/steam-verified.json") { throw 'Publisher-only readback issued a public receipt.' }
& $publisher @stage -Stage Public
$sim.Result = 1
$sim.Description = 'Previous English description'
& $publisher @stage -Stage Public
$sim.Description = $english
& $publisher @stage -Stage Public
if ($sim.Uploaded -ne 1 -or $sim.AnonymousDownloads -lt 2 -or (Test-Path "$root/Publish/steam-verified.json")) {
	throw 'Pending approval produced a receipt or duplicate upload.'
}
if (Test-Path "$root/*/config/config.vdf") { throw 'Temporary authentication file retained.' }
$stage.Root = "$root/second"
$null = New-Item -ItemType Directory $stage.Root
Copy-Item -LiteralPath "$root/Release" -Destination $stage.Root -Recurse
Invoke-TestStage Prepare
if ('existing=true' -notin (Get-Content $env:GITHUB_OUTPUT)) { throw 'No idempotent retry.' }
Assert-Blocked 'Upload disabled' { & $publisher @stage -Stage Upload }
Invoke-TestStage Verify
$sim.PublicSource = $sim.Source
& $publisher @stage -Stage Public
if ((Get-Content "$($stage.Root)/Publish/steam-verified.json" -Raw | ConvertFrom-Json).sha256 -ne $manifest.sha256) { throw 'Bad receipt.' }
if ($sim.Uploaded -ne 1 -or (Test-Path "$root/second/*/config/config.vdf")) { throw 'Duplicate upload or leaked session.' }
Write-Host 'PASS: simulated upload, credential isolation, readback, and retry without upload'

$after = $before.PSObject.Copy()
$after.Description = $english
if (Test-SteamMetadata $before $after $package) { throw 'Old preview accepted.' }
$after.Preview = 'https://images.steamusercontent.com/bad'
Assert-Blocked 'preview hash mismatch' { Test-SteamMetadata $before $after $package }
Assert-Blocked 'Unexpected Steam preview URL' { Get-SteamPreviewHash 'https://images.steamusercontent.com.example.com/new' }
$after.Preview = $sim.Preview
$attemptsMade = 0
function Get-SteamDownload {
	$script:attemptsMade++
	if ($script:attemptsMade -eq 1) { throw 'Steam network failure' }
	return "$script:root/pkg/Workshop"
}
function Get-SteamItem { $script:after }
if (!(Confirm-SteamRelease $root $before $package -Attempts 2 -Delay 0)) { throw 'Retry did not verify.' }
if ($attemptsMade -ne 2) { throw 'Expected fresh download retry.' }
$after.Description = "[quote=GithubActions(Don't Modify)]Version Summary: 2026.10:0.9.1 [/quote]`n$english"
Assert-Blocked 'Steam description mismatch' { Confirm-SteamRelease $root $before $package -Attempts 1 }
$after.Visibility = 0
Assert-Blocked 'Visibility changed' { Test-SteamMetadata $before $after $package }
function Start-Process { [pscustomobject]@{ ExitCode = 5 } }
'License expired' | Set-Content "$root/out.log"
'' | Set-Content "$root/error.log"
Assert-Blocked 'Refresh' { Invoke-SteamClient $root 'mock' }
Write-Host 'PASS: release provenance, Workshop dry run, version checks, upload policy and readback'
