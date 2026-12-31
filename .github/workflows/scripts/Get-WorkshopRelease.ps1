#Requires -Version 7.4
[CmdletBinding()]
param(
	[Parameter(Mandatory)][string]$Tag,
	[Parameter(Mandatory)][string]$Directory,
	[Parameter(Mandatory)][string]$Environment,
	[Parameter(Mandatory)][string]$ModName,
	[string]$ExpectedCommit
)
$ErrorActionPreference = 'Stop'
. "$PSScriptRoot/Release.ps1"

Assert-WorkshopDispatch
Assert-WorkshopTarget $env:STEAM_APP_ID $env:STEAM_WORKSHOP_ID $ModName $Environment
$commit = Get-PublishedReleaseCommit $Tag $ExpectedCommit
$repo = $env:GITHUB_REPOSITORY

$null = New-Item -ItemType Directory -Path $Directory
$patterns = @('--pattern','Everglow.tmod','--pattern','Everglow.tmod.sha256','--pattern','release-manifest.json')
if ($Environment -ceq 'steam-testing') { $patterns += '--pattern', "$ModName.tmod" }
Invoke-ReleaseGh release download $Tag --dir $Directory @patterns
$options = @('--repo', $repo, '--signer-workflow', "$repo/.github/workflows/publish-tmod.yml",
	'--source-ref', "refs/tags/$Tag", '--source-digest', $commit, '--deny-self-hosted-runners')
foreach ($file in 'release-manifest.json','Everglow.tmod') {
	Invoke-ReleaseGh attestation verify "$Directory/$file" @options
}
# Fetch release data only. Never execute code from the tag.
foreach ($file in 'build.txt','changelog.txt','description_workshop.txt','icon_workshop.png') {
	$content = Invoke-ReleaseGh api "repos/$repo/contents/Sources/Everglow/${file}?ref=$commit" --jq .content
	if (!$content) { throw "Missing release file: $file" }
	[IO.File]::WriteAllBytes("$Directory/$file", [Convert]::FromBase64String(($content -join '')))
}
$manifest = Get-VerifiedReleaseManifest $Directory $Tag $commit
$run = Invoke-ReleaseGh api "repos/$repo/actions/runs/$($manifest.workflowRunId)" | ConvertFrom-Json
$context = "Release workflow run $($manifest.workflowRunId)"
if ($run.conclusion -ne 'success') { throw "$context must have succeeded, got conclusion '$($run.conclusion)'." }
if ($run.head_sha -cne $commit) { throw "$context did not build $Tag at $commit." }
if ($run.event -ne 'push') { throw "$context expected a push event, got '$($run.event)'." }
if ($run.path -cne '.github/workflows/publish-tmod.yml') { throw "$context did not use .github/workflows/publish-tmod.yml." }
if ($Environment -ceq 'steam-testing') {
	# The separately built test mod must be pinned by the testing environment administrator.
	$test = Read-TModMetadata "$Directory/$ModName.tmod"
	if ((Get-FileSha256 "$Directory/$ModName.tmod") -ne $env:STEAM_TEST_SHA256) { throw "Test mod approved hash mismatch. Check STEAM_TEST_SHA256 for $ModName.tmod." }
	if ($test.Name -cne $ModName) { throw "Test mod internal name differs from STEAM_TEST_MOD ($ModName)." }
	if ($test.Version.ToString() -cne $manifest.version) { throw "Test mod version $($test.Version) differs from release version $($manifest.version)." }
}
$approvedHash = if ($Environment -ceq 'steam-testing') { $env:STEAM_TEST_SHA256 } else { $manifest.sha256 }
"sha256=$approvedHash" >> $env:GITHUB_OUTPUT
"version=$($manifest.version)" >> $env:GITHUB_OUTPUT
