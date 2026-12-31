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
. "$PSScriptRoot/Workshop.ps1"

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
# Fetch data only. All executable code comes from the protected 1.4.4 branch.
foreach ($file in 'build.txt','changelog.txt','description_workshop.txt','icon_workshop.png') {
	$content = Invoke-ReleaseGh api "repos/$repo/contents/Sources/Everglow/${file}?ref=$commit" --jq .content
	if (!$content) { throw "Missing release file: $file" }
	[IO.File]::WriteAllBytes("$Directory/$file", [Convert]::FromBase64String(($content -join '')))
}
$manifest = Get-VerifiedReleaseManifest $Directory $Tag $commit
$run = Invoke-ReleaseGh api "repos/$repo/actions/runs/$($manifest.workflowRunId)" | ConvertFrom-Json
if ($run.conclusion -ne 'success' -or $run.head_sha -cne $commit -or $run.event -ne 'push' -or
	$run.path -cne '.github/workflows/publish-tmod.yml') { throw 'Untrusted release workflow run.' }
if ($Environment -ceq 'steam-testing') {
	# The separately built test mod must be pinned by the testing environment administrator.
	$test = Read-TModMetadata "$Directory/$ModName.tmod"
	if ((Get-FileSha256 "$Directory/$ModName.tmod") -ne $env:STEAM_TEST_SHA256 -or
		$test.Name -cne $ModName -or $test.Version.ToString() -cne $manifest.version) {
		throw 'Test mod identity, version or approved hash mismatch.'
	}
}
