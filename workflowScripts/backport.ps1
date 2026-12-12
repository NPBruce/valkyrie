<#
.SYNOPSIS
    Helper to backport a Unity 6 commit to NPBruce/valkyrie (2019.4) or pull an upstream PR into plbogen2/valkyrie.
.EXAMPLE
    .\workflowScripts\backport.ps1 -Commit abc1234 -Branch fix/my-fix -OpenPr
.EXAMPLE
    .\workflowScripts\backport.ps1 -UpstreamPr 1950
#>
param(
    [string]$Commit,
    [string]$Branch,
    [switch]$OpenPr,
    [int]$UpstreamPr = 0,
    [string]$UpstreamRemote = "origin",
    [string]$ForkRemote = "fork"
)

$ErrorActionPreference = "Stop"

if ($UpstreamPr -gt 0) {
    Write-Host "Fetching PR #$UpstreamPr from $UpstreamRemote..."
    git fetch $UpstreamRemote "pull/$UpstreamPr/head:pr-$UpstreamPr"
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

    $base = git merge-base "$UpstreamRemote/master" "pr-$UpstreamPr"
    $commits = git rev-list --reverse "$base..pr-$UpstreamPr"
    foreach ($sha in $commits) {
        git cherry-pick -x $sha
        if ($LASTEXITCODE -ne 0) {
            Write-Warning "Conflict cherry-picking $sha from PR #$UpstreamPr. Resolve conflicts and run 'git cherry-pick --continue'."
            exit 1
        }
    }
    Write-Host "Applied PR #$UpstreamPr cleanly."
    exit 0
}

if ([string]::IsNullOrWhiteSpace($Commit)) {
    Write-Error "Specify either -Commit <sha> (to backport to upstream) or -UpstreamPr <num> (to pull from upstream)."
    exit 1
}

if ([string]::IsNullOrWhiteSpace($Branch)) {
    $shortSha = (git rev-parse --short $Commit).Trim()
    $Branch = "backport/$shortSha"
}

git fetch $UpstreamRemote master
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

git checkout -b $Branch "$UpstreamRemote/master"
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

git cherry-pick -x $Commit
if ($LASTEXITCODE -ne 0) {
    Write-Warning "Conflict cherry-picking $Commit onto $Branch. Resolve conflicts, then run 'git cherry-pick --continue'."
    exit 1
}

git push -u $ForkRemote $Branch
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

if ($OpenPr) {
    $title = (git log -1 --format=%s $Commit).Trim()
    gh pr create --repo NPBruce/valkyrie --head "plbogen2:$Branch" --base master --title $title --body "Backported from $Commit."
}
else {
    Write-Host "Pushed $ForkRemote/$Branch. Open PR with:"
    Write-Host "  gh pr create --repo NPBruce/valkyrie --head plbogen2:$Branch --base master"
}
