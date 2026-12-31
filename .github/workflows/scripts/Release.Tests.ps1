#Requires -Version 7.4
# Offline integration tests. Test-CiChecks.ps1 runs this in a dedicated process.
$ErrorActionPreference = 'Stop'
. "$PSScriptRoot/Release.ps1"
$root = Join-Path ([IO.Path]::GetTempPath()) ('everglow-release-' + [guid]::NewGuid().ToString('N'))
$null = New-Item -ItemType Directory -Path "$root/input"

function Assert-Blocked([string]$Expected, [scriptblock]$Action) {
	try { $null = & $Action }
	catch {
		if ($_.Exception.Message -notmatch $Expected) { throw }
		Write-Host "PASS: blocked $Expected"
		return
	}
	throw "Expected rejection: $Expected"
}

# Stub the pinned module's metadata interface. Binary format tests live with the Action.
function Write-TestMod([string]$Path, [string]$Version, [string]$Tml, [string]$Name = 'Everglow', [string]$Dependency = 'ModLiquidLib') {
	@{ Name = $Name; Version = $Version; TmlVersion = $Tml; Dependencies = @('SubworldLibrary', $Dependency) } |
		ConvertTo-Json | Set-Content -LiteralPath $Path
}
function Read-TModMetadata([string]$Path) {
	$metadata = Get-Content -LiteralPath $Path -Raw | ConvertFrom-Json
	$metadata.Version = [version]$metadata.Version
	$metadata.TmlVersion = [version]$metadata.TmlVersion
	$metadata
}
function Get-FileSha256([string]$Path) {
	(Get-FileHash -LiteralPath $Path -Algorithm SHA256).Hash.ToLowerInvariant()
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
Write-TestMod $mod '0.9.1' '2026.10.3.1'

$env:GITHUB_REPOSITORY = 'example/Everglow'
$env:STEAM_APP_ID = '1281930'
$env:STEAM_WORKSHOP_ID = '2906178094'
$env:DEFAULT_BRANCH = '1.4.5'
$env:GITHUB_REF = "refs/heads/$env:DEFAULT_BRANCH"
$env:GITHUB_EVENT_NAME = 'workflow_dispatch'
$scenario = 'ok'
# Never use a real GitHub account. Exercise both lightweight and annotated tags.
$env:GITHUB_OUTPUT = "$root/outputs.txt"
$english = '[h1]Workshop "title"[/h1]'
$fullNotes = @('v0.9.1','## 中文 "test" \path','','v0.9.0',' - First preview') -join [char]10
[IO.File]::WriteAllText($changelog, $fullNotes)
[IO.File]::WriteAllText("$root/description_workshop.txt", $english)
Copy-Item -LiteralPath "$PSScriptRoot/../../../Sources/Everglow/icon_workshop.png" -Destination $root
$fixture = @{ Root = $root; Commit = $commit; Tag = $tag; DefaultBranch = $env:DEFAULT_BRANCH }
function gh {
	$global:LASTEXITCODE = 0
	$command = $args -join ' '
	switch -Wildcard ($command) {
		'api repos/example/Everglow --jq .default_branch' { return $fixture.DefaultBranch }
		'api */git/ref/tags/*' {
			if ($scenario -eq 'annotated') { return '{"object":{"type":"tag","sha":"test"}}' }
			return (@{object = @{ type = 'commit'; sha = $fixture.Commit }} | ConvertTo-Json)
		}
		'api */git/tags/*' { return (@{object = @{ type = 'commit'; sha = $fixture.Commit }} | ConvertTo-Json) }
		'api */compare/*' {
			$expected = "repos/example/Everglow/compare/$($fixture.Commit)...$([Uri]::EscapeDataString($fixture.DefaultBranch))"
			if ($args[1] -cne $expected) { throw "Wrong branch comparison endpoint. Expected $expected." }
			if ($scenario -in 'diverged','behind','identical') { return $scenario }
			return 'ahead'
		}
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
foreach ($scenario in 'diverged','behind') {
	Assert-Blocked "ancestor of 1.4.5.*$scenario" { Get-VerifiedReleaseCommit $tag $commit }
}
$scenario = 'identical'
$fixture.DefaultBranch = 'release/1.4.6'
Assert-Blocked 'Default branch changed' { Get-VerifiedReleaseCommit $tag $commit -NewRelease }
Assert-Blocked 'Default branch changed' { Get-PublishedReleaseCommit $tag $commit }
$env:DEFAULT_BRANCH = $fixture.DefaultBranch
Assert-Blocked 'dispatch on the default branch' { Assert-WorkshopDispatch }
$env:GITHUB_REF = "refs/heads/$env:DEFAULT_BRANCH"
Assert-WorkshopDispatch
if ((Get-VerifiedReleaseCommit $tag $commit -NewRelease) -cne $commit) { throw 'Rejected the default branch tip.' }
$fixture.DefaultBranch = ''
Assert-Blocked 'did not return the default branch' { Get-VerifiedReleaseCommit $tag $commit }
$fixture.DefaultBranch = $env:DEFAULT_BRANCH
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
$outputs = Get-Content $env:GITHUB_OUTPUT
if ("sha256=$env:STEAM_TEST_SHA256" -cnotin $outputs -or 'version=0.9.1' -cnotin $outputs) { throw 'Test Action inputs differ from the approved test package.' }
Clear-Content $env:GITHUB_OUTPUT
$env:STEAM_WORKSHOP_ID = '2906178094'
& "$PSScriptRoot/Get-WorkshopRelease.ps1" $tag "$root/Release" steam-production Everglow
if (Test-Path "$root/Release/TestMod.tmod") { throw 'Production downloaded a test attachment.' }
$outputs = Get-Content $env:GITHUB_OUTPUT
if ("sha256=$($manifest.sha256)" -cnotin $outputs -or 'version=0.9.1' -cnotin $outputs) { throw 'Production Action inputs differ from the verified release.' }
foreach ($file in 'description_workshop.txt','changelog.txt','icon_workshop.png','Everglow.tmod') {
	if (!(Test-Path -LiteralPath "$root/Release/$file" -PathType Leaf)) { throw "Missing Action input $file." }
}

Assert-Blocked 'Testing requires' { Assert-WorkshopTarget 1281930 2906178094 TestMod steam-testing }
Assert-Blocked 'Testing requires' { Assert-WorkshopTarget 1281930 123 Everglow steam-testing }
Assert-Blocked 'production item' { Assert-WorkshopTarget 1281930 123 Everglow steam-production }
Assert-Blocked 'STEAM_APP_ID.*1281930' { Assert-WorkshopTarget 480 2906178094 Everglow steam-production }
Assert-Blocked 'STEAM_WORKSHOP_ID' { Assert-WorkshopTarget 1281930 '' Everglow steam-production }
Assert-Blocked 'STEAM_TEST_MOD' { Assert-WorkshopTarget 1281930 123 '' steam-testing }
foreach ($env:GITHUB_REF in 'refs/pull/42/merge',"refs/tags/$env:DEFAULT_BRANCH",'refs/heads/1.4.5') {
	Assert-Blocked 'dispatch' { Assert-WorkshopDispatch }
}
$env:GITHUB_REF = "refs/heads/$env:DEFAULT_BRANCH"
$env:GITHUB_EVENT_NAME = 'push'
Assert-Blocked 'dispatch' { Assert-WorkshopDispatch }
$env:GITHUB_EVENT_NAME = 'workflow_dispatch'
$env:DEFAULT_BRANCH = $null
Assert-Blocked 'did not provide the default branch' { Assert-WorkshopDispatch }
Write-Host 'PASS: release provenance, environment policy and verified Action inputs'

# Both workflows must use the same major line for metadata and publication.
$consumer = 'CycloneClub/tmodloader-workshop-publish'
foreach ($workflow in 'publish-tmod.yml','publish-steam.yml') {
	$uses = @(foreach ($line in Get-Content -LiteralPath "$PSScriptRoot/../$workflow") {
		if ($line -cmatch '^\s*uses:\s+(CycloneClub/tmodloader-workshop-publish\S+)') { $Matches[1] }
	})
	$expected = @("$consumer/setup@v1")
	if ($workflow -eq 'publish-steam.yml') { $expected += "$consumer@v1", "$consumer@v1" }
	if (($uses -join ',') -cne ($expected -join ',')) { throw "Unexpected Workshop Action references in $workflow." }
}
Write-Host 'PASS: draft, prepare and upload use Workshop Action v1'
