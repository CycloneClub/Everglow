#Requires -Version 7.4
# Shared by tag validation, draft creation, and Steam verification.
function Get-ReleaseVersion([string]$Tag) {
	if ($Tag -cnotmatch '\Av(?:0|[1-9][0-9]*)(?:\.(?:0|[1-9][0-9]*)){2}\z') {
		throw 'Expected vX.Y.Z without leading zeros.'
	}
	[version]$Tag.Substring(1)
}

function Get-ReleaseDraft([string]$Tag, [string]$Changelog) {
	$null = Get-ReleaseVersion $Tag
	$title = $null
	$body = [Collections.Generic.List[string]]::new()
	if (Test-Path -LiteralPath $Changelog -PathType Leaf) {
		$collect = $false
		foreach ($line in Get-Content -LiteralPath $Changelog -Encoding utf8) {
			# Stop at any version header, even if that version cannot be released by this workflow.
			if ($line -cmatch '^(v[0-9]+\.[0-9]+\.[0-9]+\S*)(?:[ \t]+-[ \t]+.+)?[ \t]*$') {
				$collect = $Matches[1] -ceq $Tag
				if ($collect) {
					if ($title) { throw "Duplicate changelog entry for $Tag." }
					$title = $line.TrimEnd()
				}
			}
			elseif ($collect) {
				$body.Add(($line -replace '^ - ', '- '))
			}
		}
	}
	$notes = ($body -join "`n").Trim([char]10)
	if ([string]::IsNullOrWhiteSpace($notes)) {
		Write-Warning "No changelog content for $Tag. Fill in the draft before publishing."
		$notes = "## 中文更新日志`n`n## English Changelog`n"
	}
	[pscustomobject]@{ Title = $title ?? "Everglow $Tag"; Body = $notes }
}

function Get-ReleaseBuild([string]$Tag, [string]$BuildFile) {
	$version = Get-ReleaseVersion $Tag
	$fields = @{}
	foreach ($line in Get-Content -LiteralPath $BuildFile) {
		if ($line -match '^\s*(version|modReferences)\s*=\s*(.*?)\s*$') {
			$fields.Add($Matches[1], $Matches[2])
		}
	}
	if (!$fields.version) { throw "Missing version in build.txt. Tag $Tag requires $version." }
	if ($fields.version -cne $version.ToString()) { throw "Tag $Tag requires version $version in build.txt, found '$($fields.version)'." }
	$dependencies = $fields.modReferences -split '\s*,\s*'
	if (($dependencies -join ',') -cne 'SubworldLibrary,ModLiquidLib') {
		throw 'Expected modReferences = SubworldLibrary, ModLiquidLib in build.txt. Review Workshop dependencies and CI load inputs.'
	}
	[pscustomobject]@{ Version = $version; Dependencies = $dependencies }
}

# The pinned tmodloader-workshop-publish/setup module supplies Read-TModMetadata and Get-FileSha256.
function Get-ReleaseManifest([string]$Tag, [string]$Commit, [string]$RunId, [string]$ModFile, [string]$BuildFile) {
	$build = Get-ReleaseBuild $Tag $BuildFile
	$mod = Read-TModMetadata $ModFile
	if ($mod.Name -cne 'Everglow') { throw 'Packaged mod internal name must be Everglow.' }
	if ($mod.Version -ne $build.Version) { throw "Packaged mod version $($mod.Version) differs from build.txt version $($build.Version)." }
	if (($mod.Dependencies -join ',') -cne ($build.Dependencies -join ',')) {
		throw "Packaged mod dependencies differ from build.txt. Expected $($build.Dependencies -join ', ')."
	}
	if ($Commit -cnotmatch '\A[0-9a-f]{40}\z') { throw 'Invalid release commit SHA.' }
	if ($RunId -notmatch '\A[1-9][0-9]*\z') { throw 'Invalid release workflowRunId.' }
	[ordered]@{
		mod = $mod.Name
		version = $mod.Version.ToString()
		tag = $Tag
		commit = $Commit
		tModLoaderVersion = $mod.TmlVersion.ToString()
		sha256 = Get-FileSha256 $ModFile
		workflowRunId = $RunId
		dependencies = $mod.Dependencies
	}
}

function Get-VerifiedReleaseManifest([string]$Directory, [string]$Tag, [string]$Commit) {
	$manifest = Get-Content -LiteralPath "$Directory/release-manifest.json" -Raw | ConvertFrom-Json -AsHashtable
	$expected = Get-ReleaseManifest $Tag $Commit $manifest.workflowRunId "$Directory/Everglow.tmod" "$Directory/build.txt"
	foreach ($key in $expected.Keys) {
		if (($expected[$key] -join ',') -cne ($manifest[$key] -join ',')) { throw "Release manifest mismatch: $key" }
	}
	$checksum = (Get-Content -LiteralPath "$Directory/Everglow.tmod.sha256" -Raw).TrimEnd()
	if ($checksum -cne "$($expected.sha256)  Everglow.tmod") { throw "Everglow.tmod.sha256 must contain '$($expected.sha256)  Everglow.tmod'." }
	$expected
}

function Invoke-ReleaseGh {
	$result = & gh @args
	if ($LASTEXITCODE -ne 0) {
		$operation = "gh $($args[0]) $($args[1])"
		if ($args[0] -eq 'attestation') { $operation += " $([IO.Path]::GetFileName($args[2]))" }
		throw "GitHub CLI failed running $operation (exit $LASTEXITCODE)."
	}
	$result
}

function Get-VerifiedReleaseCommit([string]$Tag, [string]$ExpectedCommit, [switch]$NewRelease) {
	$null = Get-ReleaseVersion $Tag
	$repo = "repos/$env:GITHUB_REPOSITORY"
	$object = (Invoke-ReleaseGh api "$repo/git/ref/tags/$Tag" | ConvertFrom-Json).object
	if ($object.type -eq 'tag') {
		$object = (Invoke-ReleaseGh api "$repo/git/tags/$($object.sha)" | ConvertFrom-Json).object
	}
	if ($object.type -ne 'commit' -or $object.sha -cnotmatch '\A[0-9a-f]{40}\z') { throw 'Invalid tag target.' }
	$commit = $object.sha
	if ($ExpectedCommit -and $commit -cne $ExpectedCommit) { throw "The release tag moved. $Tag now points to $commit." }
	# A queued or rerun workflow can outlive a default branch migration.
	$branch = Invoke-ReleaseGh api $repo --jq .default_branch
	if (!$branch) { throw 'GitHub did not return the default branch.' }
	if ($branch -cne $env:DEFAULT_BRANCH) {
		throw "Default branch changed from '$env:DEFAULT_BRANCH' to '$branch'. Start a new workflow run."
	}
	$encoded = [Uri]::EscapeDataString($branch)
	$status = Invoke-ReleaseGh api "$repo/compare/$commit...$encoded" --jq .status
	if ($status -notin 'ahead','identical') { throw "The tagged commit $commit is not an ancestor of $branch (compare status '$status')." }
	if ($NewRelease) {
		$tags = @(Invoke-ReleaseGh api "$repo/releases?per_page=100" --paginate --jq '.[].tag_name')
		if ($tags -ccontains $Tag) { throw 'This release or draft already exists.' }
	}
	$commit
}

function Get-PublishedReleaseCommit([string]$Tag, [string]$ExpectedCommit) {
	$commit = Get-VerifiedReleaseCommit $Tag $ExpectedCommit
	$release = Invoke-ReleaseGh release view $Tag --json 'tagName,isDraft,isPrerelease' | ConvertFrom-Json
	if ($release.tagName -cne $Tag) { throw "GitHub returned a release with a different tag than $Tag." }
	if ($release.isDraft) { throw "Expected a published stable release. $Tag is still a draft." }
	if ($release.isPrerelease) { throw "Expected a published stable release. $Tag is a prerelease." }
	$commit
}

function Assert-WorkshopDispatch {
	if (!$env:DEFAULT_BRANCH) { throw 'GitHub did not provide the default branch.' }
	if ($env:GITHUB_REF -cne "refs/heads/$env:DEFAULT_BRANCH" -or $env:GITHUB_EVENT_NAME -cne 'workflow_dispatch') {
		throw "Uploads require a dispatch on the default branch '$env:DEFAULT_BRANCH'."
	}
}

function Assert-WorkshopTarget([string]$AppId, [string]$WorkshopId, [string]$ModName, [string]$Environment) {
	if ($AppId -cne '1281930') { throw 'STEAM_APP_ID must be 1281930 for tModLoader.' }
	if ($WorkshopId -notmatch '\A[1-9][0-9]{0,18}\z') { throw 'STEAM_WORKSHOP_ID must contain 1 to 19 digits without leading zeros.' }
	if ($ModName -cnotmatch '\A[A-Za-z][A-Za-z0-9_]*\z') { throw 'Invalid mod name. Check STEAM_TEST_MOD for a leading letter followed by letters, digits or underscores.' }
	switch -CaseSensitive ($Environment) {
		'steam-testing' {
			if ($WorkshopId -eq '2906178094') { throw 'Testing requires a separate STEAM_WORKSHOP_ID.' }
			if ($ModName -eq 'Everglow') { throw 'Testing requires a STEAM_TEST_MOD other than Everglow.' }
		}
		'steam-production' {
			if ($WorkshopId -ne '2906178094') { throw 'Wrong production item. STEAM_WORKSHOP_ID must be 2906178094.' }
			if ($ModName -cne 'Everglow') { throw 'Production mod name must be Everglow.' }
		}
		default { throw 'Unknown Steam environment.' }
	}
}
