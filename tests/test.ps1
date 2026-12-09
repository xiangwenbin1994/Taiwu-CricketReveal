param(
    [string]$GameRoot = ''
)

$ErrorActionPreference = 'Stop'

$ProjectRoot = Split-Path -Parent $PSScriptRoot
if (-not $GameRoot) {
    $GameRoot = (Resolve-Path (Join-Path $ProjectRoot '..\..')).Path
}

$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path $csc)) {
    $csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
}
if (-not (Test-Path $csc)) {
    throw 'csc.exe not found'
}

$out = Join-Path $PSScriptRoot 'CricketDataTests.exe'
$source1 = Join-Path $ProjectRoot 'src\CricketData.cs'
$source2 = Join-Path $PSScriptRoot 'UnityEngineStub.cs'
$source3 = Join-Path $PSScriptRoot 'CricketDataTests.cs'

& $csc /nologo /target:exe /platform:anycpu /codepage:65001 "/out:$out" $source1 $source2 $source3
if ($LASTEXITCODE -ne 0) {
    throw "test compile failed with exit code $LASTEXITCODE"
}

& $out
if ($LASTEXITCODE -ne 0) {
    throw "tests failed with exit code $LASTEXITCODE"
}
