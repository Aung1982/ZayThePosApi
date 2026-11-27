# Requires running local API, a new Access Key from Swagger login, and test DB.
# Only read requests and session logout. Does not change POS business data.
$ErrorActionPreference = 'Stop'
$BASE = (Read-Host 'Local base URL (e.g. https://localhost:44392)').TrimEnd('/')
if ($BASE -notmatch '^https?://(localhost|127\.0\.0\.1)(:[0-9]+)?$') { throw 'Use a local URL only.' }
$KEY = Read-Host 'Enter fresh Access Key (do not share transcript with key)'
$DB = 'Ex_mPOS2021116_185158'
$RK = 'mPosReg1033'
$ENC = 'rU_Rcbf2723334_395359'
$OTHER = 'Ex_mPOS20261125_1584'
$H = @{'X-Zaythe-Access-Key'=$KEY}
$pass = 0; $total = 0
function Test-Status([string]$Name, [string]$Method, [string]$Path, [int]$Expected, [hashtable]$Headers=@{}, [string]$Body='') {
    $script:total++
    $p = @{Uri=($BASE+$Path); Method=$Method; Headers=$Headers; TimeoutSec=30; UseBasicParsing=$true}
    if ($Method -eq 'POST') { $p.ContentType='application/json'; $p.Body=$Body }
    try { $res = Invoke-WebRequest @p; $code = [int]$res.StatusCode }
    catch { if ($null -eq $_.Exception.Response) { Write-Host "$Name : transport error"; return }; $code = [int]$_.Exception.Response.StatusCode }
    if ($code -eq $Expected) { $script:pass++; Write-Host "$Name : $code PASS" }
    else { Write-Host "$Name : $code FAIL (expected $Expected)" }
}
Test-Status 'Health' 'GET' '/health/live' 200
Test-Status 'Session' 'GET' '/api/Auth/Session' 200 $H
Test-Status 'Expense titles' 'POST' "/api/Setting/GetLoadExpTitle/$DB" 200 $H '{"RegKey":"mPosReg1033"}'
Test-Status 'Legacy store list' 'GET' "/api/SpleshData/getStore/test/test/$ENC/$RK" 200 $H
Test-Status 'Wrong rKey' 'POST' "/api/Setting/GetLoadExpTitle/$DB" 403 $H '{"RegKey":"InvalidRegKey"}'
Test-Status 'Wrong DB' 'POST' "/api/Setting/GetLoadExpTitle/$OTHER" 403 $H '{"RegKey":"mPosReg1033"}'
Test-Status 'Wrong legacy rKey' 'GET' "/api/SpleshData/getStore/test/test/$ENC/InvalidRegKey" 403 $H
Test-Status 'No key' 'POST' "/api/Setting/GetLoadExpTitle/$DB" 401 @{} '{"RegKey":"mPosReg1033"}'
# No actual query supplied; middleware must block before legacy controller runs.
Test-Status 'Blocked raw SQL API' 'POST' "/api/Setting/GetSpEdit/$DB" 403 $H '{"RegKey":"mPosReg1033"}'
Test-Status 'Logout' 'POST' '/api/Auth/Logout' 200 $H '{}'
Test-Status 'Revoked key' 'GET' '/api/Auth/Session' 401 $H
$KEY = $null; $H = $null
Write-Host "$pass/$total status tests passed. Inspect data and login behavior separately."
if ($pass -ne $total) { throw 'One or more tests failed.' }
