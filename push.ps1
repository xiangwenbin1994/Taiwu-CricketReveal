param(
    [string]$RepoUrl = 'https://github.com/xiangwenbin1994/Taiwu-CricketReveal.git',
    [string]$Branch = 'master'
)

$ErrorActionPreference = 'Stop'
Set-Location -LiteralPath $PSScriptRoot

if (-not (Get-Command git -ErrorAction SilentlyContinue)) {
    throw 'git not found in PATH.'
}

$current = (git rev-parse --abbrev-ref HEAD 2>$null)
if ($LASTEXITCODE -ne 0) {
    throw 'This folder is not a git repository. Run build.ps1 and git init first.'
}
if ($current -ne $Branch) {
    Write-Warning "Current branch is '$current', expected '$Branch'. The push will use '$Branch'."
}

$remote = (git remote get-url origin 2>$null)
if ($LASTEXITCODE -ne 0) {
    git remote add origin $RepoUrl
}
elseif ($remote -ne $RepoUrl) {
    git remote set-url origin $RepoUrl
}

Write-Host "Repository: $RepoUrl"
Write-Host "Branch    : $Branch"
Write-Host ''
Write-Host 'A GitHub Personal Access Token is required. It is used only for this process,'
Write-Host 'and is never written to the repository, .git/config, or ~/.git-credentials.'
Write-Host 'Recommended: fine-grained token with Contents: Read and write for this repository.'
Write-Host 'Revoke the token on GitHub after the push.'
Write-Host ''

$user = Read-Host 'GitHub username [xiangwenbin1994]'
if ([string]::IsNullOrWhiteSpace($user)) {
    $user = 'xiangwenbin1994'
}

$secure = Read-Host 'GitHub PAT (input hidden)' -AsSecureString
$bstr = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($secure)
$token = $null
try {
    $token = [Runtime.InteropServices.Marshal]::PtrToStringBSTR($bstr)
}
finally {
    [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($bstr)
}

if ([string]::IsNullOrWhiteSpace($token)) {
    throw 'No token entered.'
}

$basic = [Convert]::ToBase64String([Text.Encoding]::ASCII.GetBytes(($user + ':' + $token)))
$token = $null

$oldPrompt = $env:GIT_TERMINAL_PROMPT
$env:GIT_TERMINAL_PROMPT = '0'
try {
    git -c http.sslBackend=openssl -c "http.extraheader=AUTHORIZATION: basic $basic" push -u origin $Branch
    if ($LASTEXITCODE -ne 0) {
        throw "git push failed with exit code $LASTEXITCODE"
    }
}
finally {
    $env:GIT_TERMINAL_PROMPT = $oldPrompt
    $basic = $null
}

Write-Host ''
Write-Host 'Push completed. Remember to revoke the PAT on GitHub.'
