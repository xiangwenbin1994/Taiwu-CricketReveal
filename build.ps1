param(
    [string]$GameRoot = '',
    [string]$RefAssembly = '',
    [switch]$SkipZip
)

$ErrorActionPreference = 'Stop'

$ProjectRoot = $PSScriptRoot
if (-not $GameRoot) {
    $GameRoot = (Resolve-Path (Join-Path $ProjectRoot '..\..')).Path
}

$Managed = Join-Path $GameRoot 'The Scroll Of Taiwu Alpha V1.0_Data\Managed'
if (-not (Test-Path $Managed)) {
    throw "Managed folder not found: $Managed"
}

$running = @(Get-Process -ErrorAction SilentlyContinue | Where-Object { $_.ProcessName -like 'The Scroll Of Taiwu*' })
if ($running.Count -gt 0) {
    Write-Warning 'Game appears to be running. Close it before building/installing.'
}

$RefDir = Join-Path $ProjectRoot 'ref'
New-Item -ItemType Directory -Force -Path $RefDir | Out-Null
$RefDll = Join-Path $RefDir 'Assembly-CSharp.decrypted.dll'

if ($RefAssembly) {
    if (-not (Test-Path $RefAssembly)) {
        throw "RefAssembly not found: $RefAssembly"
    }
    Copy-Item -LiteralPath $RefAssembly -Destination $RefDll -Force
}

if (-not (Test-Path $RefDll)) {
    $recoveryDecrypted = Join-Path $GameRoot 'CheatModFix\recovery\Assembly-CSharp.decrypted.dll'
    if (Test-Path $recoveryDecrypted) {
        Write-Host "Using decrypted reference: $recoveryDecrypted"
        Copy-Item -LiteralPath $recoveryDecrypted -Destination $RefDll -Force
    }
    else {
        $decryptScript = Join-Path $GameRoot 'CheatModFix\recovery\02_decrypt.ps1'
        if (Test-Path $decryptScript) {
            Write-Host "No decrypted reference found; running $decryptScript"
            & powershell.exe -NoLogo -NoProfile -ExecutionPolicy Bypass -File $decryptScript -Base (Join-Path $GameRoot 'CheatModFix')
            if ($LASTEXITCODE -ne 0) {
                throw "02_decrypt.ps1 failed with exit code $LASTEXITCODE"
            }
            if (-not (Test-Path $recoveryDecrypted)) {
                throw "02_decrypt.ps1 did not produce $recoveryDecrypted"
            }
            Copy-Item -LiteralPath $recoveryDecrypted -Destination $RefDll -Force
        }
        else {
            throw "No decrypted Assembly-CSharp reference found. Use -RefAssembly <path> or run CheatModFix\recovery\02_decrypt.ps1 first."
        }
    }
}

$dnlib = Join-Path $Managed 'dnlib.dll'
if (-not (Test-Path $dnlib)) {
    $dnlib = Join-Path $GameRoot 'CheatModFix\recovery\dnlib.dll'
}
if (-not (Test-Path $dnlib)) {
    throw "dnlib.dll not found (looked in Managed and CheatModFix\recovery)."
}
[void][System.Reflection.Assembly]::Load([System.IO.File]::ReadAllBytes($dnlib))

Write-Host 'Validating reference assembly...'
$module = [dnlib.DotNet.ModuleDefMD]::Load($RefDll)
try {
    $getQuqu = @($module.GetTypes() | Where-Object { $_.FullName -eq 'GetQuquWindow' })
    if ($getQuqu.Count -eq 0) {
        throw 'GetQuquWindow not found in reference assembly.'
    }
    $ququ = $getQuqu[0]
    foreach ($fieldName in @('cricketDate', 'placeImage')) {
        if (-not ($ququ.Fields | Where-Object { $_.Name -eq $fieldName })) {
            throw "GetQuquWindow.$fieldName not found in reference assembly."
        }
    }
    foreach ($methodName in @('SetGetQuquWindow', 'CloseGetQuquWindow', 'OnDisable')) {
        if (-not ($ququ.Methods | Where-Object { $_.Name -eq $methodName })) {
            throw "GetQuquWindow.$methodName not found in reference assembly."
        }
    }

    $dateFile = @($module.GetTypes() | Where-Object { $_.FullName -eq 'DateFile' })
    if ($dateFile.Count -eq 0) {
        throw 'DateFile not found in reference assembly.'
    }
    foreach ($fieldName in @('cricketDate', 'font')) {
        if (-not ($dateFile[0].Fields | Where-Object { $_.Name -eq $fieldName })) {
            throw "DateFile.$fieldName not found in reference assembly."
        }
    }
}
finally {
    $module.Dispose()
}

$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path $csc)) {
    $csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
}
if (-not (Test-Path $csc)) {
    throw 'csc.exe not found'
}

$out = Join-Path $ProjectRoot 'CricketReveal.dll'
$sources = @(Get-ChildItem -LiteralPath (Join-Path $ProjectRoot 'src') -Filter '*.cs' |
    Sort-Object Name |
    ForEach-Object { $_.FullName })

$references = @(
    $RefDll,
    (Join-Path $Managed '0Harmony12.dll'),
    (Join-Path $Managed 'UnityEngine.CoreModule.dll'),
    (Join-Path $Managed 'UnityEngine.UI.dll'),
    (Join-Path $Managed 'UnityEngine.IMGUIModule.dll'),
    (Join-Path $Managed 'UnityEngine.UIModule.dll'),
    (Join-Path $Managed 'UnityEngine.TextRenderingModule.dll'),
    (Join-Path $Managed 'UnityEngine.InputModule.dll'),
    (Join-Path $Managed 'UnityEngine.dll')
)

foreach ($reference in $references) {
    if (-not (Test-Path $reference)) {
        throw "Reference not found: $reference"
    }
}

Write-Host "Compiling $out ..."
$cscArgs = @('/nologo', '/target:library', '/platform:anycpu', '/codepage:65001', "/out:$out")
foreach ($reference in $references) {
    $cscArgs += "/r:$reference"
}
$cscArgs += $sources
& $csc @cscArgs
if ($LASTEXITCODE -ne 0) {
    throw "csc failed with exit code $LASTEXITCODE"
}

Write-Host 'Validating built assembly...'
$built = [dnlib.DotNet.ModuleDefMD]::Load($out)
try {
    $main = @($built.GetTypes() | Where-Object { $_.FullName -eq 'CricketReveal.Main' })
    if ($main.Count -eq 0) {
        throw 'CricketReveal.Main not found in built assembly.'
    }
    $load = @($main[0].Methods | Where-Object {
        $_.Name -eq 'Load' -and $_.IsStatic -and $_.MethodSig.Params.Count -eq 0
    })
    if ($load.Count -eq 0) {
        throw 'CricketReveal.Main.Load() (parameterless static) not found.'
    }

    foreach ($patchType in @(
        'CricketReveal.Patch_SetGetQuquWindow',
        'CricketReveal.Patch_CloseGetQuquWindow',
        'CricketReveal.Patch_OnDisable',
        'CricketReveal.Patch_DisablePolymorph',
        'CricketReveal.Patch_DisableHighLevelPolymorph',
        'CricketReveal.Patch_QuquCatchContext',
        'CricketReveal.Patch_QuquGetItemList',
        'CricketReveal.Patch_QuquGetItemInt'
    )) {
        if (-not ($built.GetTypes() | Where-Object { $_.FullName -eq $patchType })) {
            throw "Patch type not found: $patchType"
        }
    }

    foreach ($requiredType in @(
        'CricketReveal.SettingsGUI',
        'CricketReveal.CricketLuck'
    )) {
        if (-not ($built.GetTypes() | Where-Object { $_.FullName -eq $requiredType })) {
            throw "Required type not found: $requiredType"
        }
    }

    Write-Host 'Assembly references:'
    foreach ($assemblyRef in $built.GetAssemblyRefs()) {
        Write-Host ("  {0} {1}" -f $assemblyRef.Name, $assemblyRef.Version)
    }
}
finally {
    $built.Dispose()
}

$configPath = Join-Path $ProjectRoot 'config.txt'
if (-not (Test-Path $configPath)) {
    Set-Content -LiteralPath $configPath -Encoding UTF8 -Value @(
        '# 蛐蛐透视 配置',
        'enabled=true',
        'showEmpty=true',
        'fontSize=28',
        'offsetY=10',
        'debug=false',
        'disablePolymorph=false'
    )
}

$modsDir = Split-Path -Parent $ProjectRoot
$ummXml = Join-Path $modsDir 'UnityModManager.xml'
if (Test-Path $ummXml) {
    Copy-Item -LiteralPath $ummXml -Destination "$ummXml.bak" -Force
    try {
        [xml]$document = Get-Content -LiteralPath $ummXml -Raw -Encoding UTF8
        $modParams = $document.Param.ModParams
        if (-not $modParams) {
            $modParams = $document.CreateElement('ModParams')
            [void]$document.Param.AppendChild($modParams)
        }

        $exists = @($modParams.Mod | Where-Object { $_.Id -eq 'CricketReveal' }).Count -gt 0
        if (-not $exists) {
            $newMod = $document.CreateElement('Mod')
            $newMod.SetAttribute('Id', 'CricketReveal')
            $newMod.SetAttribute('Enabled', 'true')
            [void]$modParams.AppendChild($newMod)
            $document.Save($ummXml)
            Write-Host 'Added CricketReveal to UnityModManager.xml'
        }
        else {
            Write-Host 'CricketReveal already present in UnityModManager.xml'
        }
    }
    catch {
        Write-Warning "Failed to update UnityModManager.xml: $($_.Exception.Message)"
    }
}
else {
    Write-Warning "UnityModManager.xml not found: $ummXml"
}

if (-not $SkipZip) {
    $dist = Join-Path $ProjectRoot 'dist'
    New-Item -ItemType Directory -Force -Path $dist | Out-Null
    $stage = Join-Path $dist 'CricketReveal'
    if (Test-Path $stage) {
        Remove-Item -LiteralPath $stage -Recurse -Force
    }
    New-Item -ItemType Directory -Force -Path $stage | Out-Null
    foreach ($fileName in @('Info.json', 'CricketReveal.dll', 'config.txt', 'README.md', 'LICENSE')) {
        $source = Join-Path $ProjectRoot $fileName
        if (Test-Path $source) {
            Copy-Item -LiteralPath $source -Destination $stage -Force
        }
    }
    $zip = Join-Path $dist 'CricketReveal-1.1.7.zip'
    if (Test-Path $zip) {
        Remove-Item -LiteralPath $zip -Force
    }
    Compress-Archive -LiteralPath $stage -DestinationPath $zip -Force
    Remove-Item -LiteralPath $stage -Recurse -Force
    Write-Host "Created $zip"
}

Write-Host ''
Write-Host 'Build complete.'
Write-Host "  DLL    : $out"
Write-Host '  Install: Mods\CricketReveal (in place)'
