> HISTORICAL ONLY: This is the original Stage 1 guide, not the current .NET 8 or deployed configuration. Follow README.md instead. LegacyRoutePassword and AllowedDatabases instructions below are obsolete for this uploaded source.

# ZayThePosApi / TharPosApi — reviewed source (Stage 1)

This is a development and **private test** release, not a production/customer go-live package. The original solution and all 11 controllers are included. No server, database, DNS, existing StdPosApi, Control API or FTP service has been changed. The project continues to target .NET 10.

## 1. Open and build on Windows

Extract into a NEW folder (keep the original ZIP and solution). Open `ZayThePosApi.sln` using Visual Studio with .NET 10 support. Alternatively, from the solution folder:

```powershell
dotnet --list-sdks
dotnet restore .\ZayThePosApi.sln
dotnet build .\ZayThePosApi.sln -c Debug --no-restore
dotnet build .\ZayThePosApi.sln -c Release --no-restore
dotnet list .\ExMPosApi\ZayThePosApi.csproj package --vulnerable --include-transitive
```

No .NET SDK was available in the review environment; these commands have NOT been executed successfully. Treat any compile/restore warning/error as a test finding; do not publish to customers before checking it.

## 2. Debug SQL connection

Edit `ExMPosApi/appsettings.Development.json`. The Visual Studio launch profiles now use `Development`, and the Project profile launches Swagger.

Default (Windows local SQL with Windows Authentication):

```json
{
  "AppSettings": {
    "SrvDbHost": "127.0.0.1",
    "SrvDbPort": 1433,
    "UseWindowsAuthentication": true,
    "TrustServerCertificate": true
  }
}
```

The Windows SQL instance must listen on the specified TCP port, and the developer's Windows identity must have permission to the ISOLATED test DB. Adjust host/port for a named instance's TCP port if necessary. To use SQL Authentication instead, set `UseWindowsAuthentication` to `false` and set `SrvDbUser` to the dedicated test SQL login in this file. From the solution folder set the password outside source control:

```powershell
dotnet user-secrets set "AppSettings:SrvDbPwd" "YOUR_TEST_SQL_PASSWORD" --project .\ExMPosApi\ZayThePosApi.csproj
```

For legacy routes with `SrvName`/`SrvPwd` parameters, use a **separate dummy/private test secret**:

```powershell
dotnet user-secrets set "AppSettings:LegacyRoutePassword" "YOUR_SEPARATE_TEST_ROUTE_SECRET" --project .\ExMPosApi\ZayThePosApi.csproj
```

Supply this value using the existing encoding convention for each legacy action (most decode with `UnHideKey`; `TestApi` and the two export actions use the original raw password convention). Incoming server addresses are ignored for SQL connection routing. Do NOT use actual SQL/admin/customer passwords in URLs or Swagger.

For a safe test, add a DB allowlist (replace with your isolated test DB name):

```powershell
dotnet user-secrets set "AppSettings:AllowedDatabases:0" "YourIsolatedTestDatabase" --project .\ExMPosApi\ZayThePosApi.csproj
```

For report export, set an absolute, private, writable output directory (not the old public FTP directory):

```powershell
dotnet user-secrets set "FileStorage:ExportPath" "C:\ZaytheTest\Exports" --project .\ExMPosApi\ZayThePosApi.csproj
```

Run `dotnet run --project .\ExMPosApi\ZayThePosApi.csproj --launch-profile ExMPosApi` or press F5. Open `https://localhost:5001/swagger` (or the displayed HTTP URL). If the development HTTPS certificate is not trusted, run `dotnet dev-certs https --trust` on Windows. `GET /health/live` reports process liveness only; it is not a DB connectivity check. Never bind a Development instance to a public interface.

## 3. Production-mode package / private Ubuntu test only

```powershell
dotnet publish .\ExMPosApi\ZayThePosApi.csproj -c Release -f net10.0 -r linux-x64 --self-contained false -o .\publish-linux
```

The intended deployment folder is `/var/www/zaythe/tharposapi/`, with a distinct service account and `127.0.0.1:5002`. The entry DLL is expected to be `ZayThePosApi.dll` (verify published files). Each future server runs the SAME package, with its own local SQL login/password, DB assignment and export folder. Central Control keeps issuing the customer-specific HostApi route. Do not change existing customer registration routes during private tests.

`appsettings.Production.json` already selects `127.0.0.1:1433`, SQL Authentication, and the proposed user `TharPosApiUser`. This login does not exist merely because the JSON specifies it. Create and grant a dedicated login ONLY to a new disposable/scrubbed test DB. Do not grant server admin, db_owner, access to existing customer DBs, or the Control database. Existing procedures that execute dynamic SQL may require further reviewed permissions.

Suggested server-only environment file `/etc/zaythe/tharposapi.env` (root-owned mode 600; never upload to source repository or FTP):

```ini
ASPNETCORE_ENVIRONMENT=Production
AppSettings__SrvDbUser=TharPosApiUser
AppSettings__SrvDbPwd="REPLACE_WITH_TEST_SQL_PASSWORD"
AppSettings__LegacyRoutePassword="REPLACE_WITH_SEPARATE_TEST_ROUTE_SECRET"
AppSettings__AllowedDatabases__0=YourIsolatedTestDatabase
LegacyApi__EnablePrivateTesting=false
LegacyApi__TestAccessKey="REPLACE_WITH_RANDOM_32_PLUS_CHARACTER_SECRET"
FileStorage__ExportPath=/srv/zaythe/tharposfiles/exports
```

This is an example, NOT an installed service. Keep `EnablePrivateTesting=false` for initial process startup. It is deliberately disabled by default: all existing API routes return 503 in non-Development mode except `/health/live`. To conduct PRIVATE tests after validating isolation, use a random secret (e.g. `openssl rand -hex 32`), change `EnablePrivateTesting=true`, and pass header `X-Zaythe-Test-Key` on test requests. A missing/incorrect key returns 401. This is a test gate, not tenant authorization. Do not publish this key in a customer app or use it as public production authentication.

Suggested systemd settings, after creating the dedicated Linux user and directories:

```ini
[Unit]
Description=ZayThe POS API private test
After=network.target mssql-server.service

[Service]
WorkingDirectory=/var/www/zaythe/tharposapi
ExecStart=/usr/bin/dotnet /var/www/zaythe/tharposapi/ZayThePosApi.dll --urls http://127.0.0.1:5002
EnvironmentFile=/etc/zaythe/tharposapi.env
User=tharposapi
Group=tharposapi
Restart=on-failure
RestartSec=10

[Install]
WantedBy=multi-user.target
```

Use `curl http://127.0.0.1:5002/health/live` on the server. Test remotely with an SSH tunnel if needed; do not add a public Nginx route or firewall rule for port 5002 at this stage. The proposed `tharapi.zaythe.shop` domain and public TLS reverse proxy are for a later, secured release. No change to existing `zaythe.shop`, `api.zaythe.shop`, port 8090, FTP port 21, or SQL port 1433 is required.

## 4. Report export changes

`RptDataController.DownCsvToPc_API` and `DownCDataCsvToPc_API` now use managed SQL + text/ZIP generation instead of Windows `cmd.exe`, `chcp`, and external `sqlcmd`. Existing route signatures, filenames and JSON result column `AID` are retained. The caller-supplied `path_` no longer determines where the server writes files. Files go to `FileStorage:ExportPath/<dbName>/<rkey>/` and should be owned by the API service. Output is UTF-8 without BOM, CRLF, apostrophe-delimited with a header and separator line. Exact `sqlcmd` widths/date/decimal formatting and escaping are not guaranteed; compare against a known-good legacy export and the POS importer before enabling these actions. HTTPS retrieval/upload is not implemented yet; do not make this folder a public FTP/web directory.

## 5. Tests required before deployment

Use an isolated test DB only. Verify restore/build and Swagger startup; valid/invalid login and permission; two different customers and databases (ensure no cross-tenant access); add/edit customer including apostrophes; sale/purchase, duplicate and concurrent voucher saves; draft return/delete with identical voucher numbers under different registration keys; returns, FIFO/last price, stock and balance; daily/monthly/yearly P&L including January/fixed assets; export format and importer; offline queue replay (if used); SQL outage/error response; restart and Linux private tests.

See `PROJECT_REVIEW.md` for outstanding release blockers and `STATIC_CHECKS.txt` for what was actually verified. A later release must replace raw SQL client payloads with typed, parameterized server-side operations and implement server-side authenticated tenant/database/registration authorization. Do not bypass the production test gate to put this package in use by real customers.
