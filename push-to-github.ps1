#Requires -Version 5.1
<#
.SYNOPSIS
  Create GitHub repo sheepdemoAI and push main (needs a Personal Access Token once).

.EXAMPLE
  $env:GITHUB_TOKEN = "ghp_xxxxxxxx"
  .\push-to-github.ps1
#>
param(
    [string] $RepoName = "sheepdemoAI",
    [switch] $Private
)

$ErrorActionPreference = "Stop"
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12

$git = "C:\Program Files\Git\cmd\git.exe"
if (-not (Test-Path $git)) {
    $git = "git"
}

$token = $env:GITHUB_TOKEN
if ([string]::IsNullOrWhiteSpace($token)) {
    Write-Host ""
    Write-Host "GITHUB_TOKEN is not set." -ForegroundColor Yellow
    Write-Host ""
    Write-Host "Do this once:" -ForegroundColor Cyan
    Write-Host "  1. Open https://github.com/settings/tokens"
    Write-Host "  2. Generate new token (classic), check scope: repo"
    Write-Host "  3. Copy the token, then run:"
    Write-Host '       $env:GITHUB_TOKEN = "paste_here"' -ForegroundColor Green
    Write-Host "  4. Run: .\push-to-github.ps1"
    Write-Host ""
    exit 1
}

$headers = @{
    Authorization = "Bearer $token"
    Accept        = "application/vnd.github+json"
    "User-Agent"  = "sheepdemoAI-push-script"
}

Write-Host "Fetching GitHub login..." -ForegroundColor Cyan
$user = Invoke-RestMethod -Uri "https://api.github.com/user" -Headers $headers -Method Get
$login = $user.login
Write-Host "Account: $login" -ForegroundColor Green

$repoExists = $false
try {
    $null = Invoke-RestMethod -Uri "https://api.github.com/repos/$login/$RepoName" -Headers $headers -Method Get
    $repoExists = $true
} catch {
    $code = $null
    if ($_.Exception.Response) {
        $code = [int]$_.Exception.Response.StatusCode.value__
    }
    if ($code -ne 404) {
        throw
    }
}

if (-not $repoExists) {
    Write-Host "Creating repo $RepoName ..." -ForegroundColor Cyan
    $body = @{
        name        = $RepoName
        description = "Unity SheepDemo / sheepdemoAI"
        private     = [bool]$Private
        auto_init   = $false
    } | ConvertTo-Json
    Invoke-RestMethod -Uri "https://api.github.com/user/repos" -Headers $headers -Method Post -Body $body -ContentType "application/json" | Out-Null
    Write-Host "Created: https://github.com/$login/$RepoName" -ForegroundColor Green
} else {
    Write-Host "Repo already exists, skip create: https://github.com/$login/$RepoName" -ForegroundColor Yellow
}

$root = Split-Path -Parent $MyInvocation.MyCommand.Path
Push-Location $root

try {
    $remoteUrl = "https://github.com/$login/$RepoName.git"
    $remotes = & $git remote 2>$null
    if ($remotes -contains "origin") {
        & $git remote set-url origin $remoteUrl
    } else {
        & $git remote add origin $remoteUrl
    }

    Write-Host "Pushing main ..." -ForegroundColor Cyan
    $enc = [System.Uri]::EscapeDataString($token)
    $pushUrl = "https://x-access-token:$enc@github.com/$login/$RepoName.git"
    & $git push $pushUrl main
    if ($LASTEXITCODE -ne 0) {
        Write-Host "Push failed. Check token (repo scope) and network." -ForegroundColor Red
        exit $LASTEXITCODE
    }

    & $git branch --set-upstream-to=origin/main main 2>$null
    Write-Host ""
    $done = "Done. Open: https://github.com/$login/$RepoName"
    Write-Host $done -ForegroundColor Green
} finally {
    Pop-Location
}
