# ZayThePosApi / TharPosApi - .NET 8 / Visual Studio 2022 (local development)

Temporary local development copy derived from the uploaded `ZayThePosApi_Reviewed_Stage1(1).zip`. Keep the original ZIP and existing .NET 10 production deployment intact. Microsoft ended .NET 8 support on 2026-11-10; do not deploy this build to public production. Move the finished source back to a supported .NET 10 SDK/runtime and compatible tooling before deployment.

## Open and build

1. Extract into a NEW folder. Do not overwrite the old project or copy its `.vs`, `bin`, `obj`, or `*.user` files.
2. Install the .NET 8 x64 SDK if missing (prefer the final 8.0.428 SDK), and ensure Visual Studio 2022 17.8+ has the ASP.NET and web development workload. For 8.0.4xx, a current VS 2022 17.14 installation is recommended. Official SDK: https://dotnet.microsoft.com/en-us/download/dotnet/8.0
3. In PowerShell, change to the extracted folder containing `global.json` and `ZayThePosApi.sln`:

```powershell
dotnet --list-sdks
dotnet --version
dotnet restore .\ZayThePosApi.sln
dotnet build .\ZayThePosApi.sln -c Debug --no-restore
```

`dotnet --version` should report 8.0.xxx. `global.json` permits installed .NET 8 feature bands starting at 8.0.100, but does not roll forward to .NET 9/10. Open `ZayThePosApi.sln` in Visual Studio 2022 and select the `ExMPosApi` project launch profile (not IIS Express) for local testing. If CLI build succeeds but VS still cannot load, inspect the VS Output window; confirm its ASP.NET workload and repair the VS installation if its project-system components still fail. Do not keep generating new solutions.

## SQL configuration and local Swagger

Existing `UserSecretsId` is preserved. If your existing development SQL secret is available under the same Windows profile, no re-entry is necessary. Otherwise set it locally; never send the actual password to anyone:

```powershell
dotnet user-secrets set "AppSettings:SrvDbPwd" "YOUR_LOCAL_TEST_SQL_PASSWORD" --project .\ExMPosApi\ZayThePosApi.csproj
```

Existing development SQL host, port, SQL user and certificate configuration have been preserved exactly. Use only disposable/scrubbed test data. `Program.cs` uses the Development environment for local Swagger at https://localhost:5001/swagger or http://localhost:5000/swagger. If necessary, `dotnet dev-certs https --trust` on Windows. To run without Visual Studio:

```powershell
dotnet run --project .\ExMPosApi\ZayThePosApi.csproj --launch-profile ExMPosApi
```

Do not publish a Development instance or bind it publicly. Existing Production `X-Zaythe-Test-Key` gate and private Swagger rules are unchanged. `LegacyRoutePassword` and `AllowedDatabases` are not required by the uploaded dynamic database connection code; obsolete empty settings are preserved unchanged to minimize changes. The new dynamic access key/IMemoryCache design has NOT been implemented in this copy. Raw SQL and customer isolation remain production blockers.

## Changes and verification

- TargetFramework remains net8.0 (already set in the uploaded csproj).
- SDK pin changed from .NET 10 to .NET 8; cleaned VS solution, retaining original project GUID and correct relative path.
- LinuxX64 publish profile aligned to net8.0 and made output path relative. This profile is for compatibility only, not authorization to deploy to production.
- All C# files, controller routes, packages and appsettings preserved byte-for-byte; no SQL or business logic changes.
- Removed .vs, bin, obj, *.user, duplicate diagnostic solution, and empty scratch text file.
- Swashbuckle.AspNetCore 10.3.1 and Microsoft.Data.SqlClient 6.1.8 have net8.0 support; Newtonsoft.Json 13.0.4 supports compatible frameworks. No package downgrade required.
- Archive structure, XML/JSON and preserved files statically verified. The conversion environment did not have the .NET SDK and could not resolve SDK/NuGet download hosts. Restore/build/Visual Studio startup have NOT been tested in this environment.

For a supported production release, use .NET 10 and a compatible SDK pin/toolchain, restore/build/publish in a separate output directory, then validate authentication, tenant isolation and business operations before deployment. Do not overwrite the running Ubuntu service with this local-development copy.

`README_STAGE1_HISTORY.md`, `PROJECT_REVIEW.md`, `STATIC_CHECKS.txt`, and `TEST_SQL_LOGIN_TEMPLATE.sql` are retained for historical reference, not current instructions.
