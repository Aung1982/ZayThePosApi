param([string]$OutputDir = (Join-Path $PSScriptRoot 'publish-net10-linux'))
$ErrorActionPreference = 'Stop'
$OutputDir = [System.IO.Path]::GetFullPath($OutputDir)
if (Test-Path -LiteralPath $OutputDir) {
    throw 'Choose a new output directory. Do not mix old and new publish files.'
}
$stage = Join-Path ([System.IO.Path]::GetTempPath()) ('ZayThePublish-' + [Guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $stage | Out-Null
$entered = $false
try {
    $src = Join-Path $PSScriptRoot 'ExMPosApi'
    $dest = Join-Path $stage 'ExMPosApi'
    & robocopy $src $dest /E /XD bin obj .vs /XF '*.user' '*.suo' /NFL /NDL /NJH /NJS /NP | Out-Null
    if ($LASTEXITCODE -gt 7) { throw "Source staging failed: $LASTEXITCODE" }
    '{"sdk":{"version":"10.0.100","rollForward":"latestFeature","allowPrerelease":false}}' | Set-Content -LiteralPath (Join-Path $stage 'global.json') -Encoding Ascii
    Push-Location $stage
    $entered = $true
    & dotnet --version
    if ($LASTEXITCODE -ne 0) { throw '.NET 10 SDK is required for publishing.' }
    & dotnet publish (Join-Path $dest 'ZayThePosApi.csproj') -c Release -p:PosTargetFramework=net10.0 -f net10.0 -r linux-x64 --self-contained false -p:UseAppHost=false -o $OutputDir
    if ($LASTEXITCODE -ne 0) { throw "Publish failed: $LASTEXITCODE" }
    $rc = Get-Content -Raw -LiteralPath (Join-Path $OutputDir 'ZayThePosApi.runtimeconfig.json') | ConvertFrom-Json
    if ($rc.runtimeOptions.tfm -ne 'net10.0') { throw 'Unexpected publish target. Do not deploy.' }
    Write-Host "Publish succeeded: $OutputDir"
    Write-Host 'This script does not upload files or change server settings.'
} finally {
    if ($entered) { Pop-Location }
    Remove-Item -LiteralPath $stage -Recurse -Force
}
