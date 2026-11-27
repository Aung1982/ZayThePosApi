ZayThePosApi - optional ControlRegistry validation
Base: PublicSession NET8 project + FullApi Session Patch + SharedLogin Fix.
Replace only ExMPosApi/ControlRegistry.cs and ExMPosApi/Controllers/AuthController.cs.
No new SQL login, no changes to business controllers, route parameters, session manager or shared SQL connection.
Production systemd environment: ControlRegistry__Enabled=false
Default remains true; when disabled the registry lookup is skipped, but customer TblAccount credential, rKey and existing expiry/pilot checks remain in place.
Build in Visual Studio 2022 and test local login. Publish from the solution root to a new output directory:
powershell -ExecutionPolicy Bypass -File .\PUBLISH_NET10_LINUX.ps1 -OutputDir .\publish-net10-linux-v2
Do not overwrite existing publish files. Do not deploy until build and publish succeed.
Static source diff checked; compilation and live production testing not performed here.
