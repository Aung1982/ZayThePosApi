# ZayThePosApi - Public Session revision (current uploaded project)

Read `README_FIRST_MM.md` first. This is a complete source project for VS2022/.NET 8 local testing, with a separate CLI .NET 10 Linux publish path. It is a limited public-session release, not a full POS production release. All 11 original business controller files are byte-for-byte unchanged, including the raw SQL endpoints. Public mode permits only Auth and 20 reviewed fixed-read actions. Other routes remain in source but are denied; do not enable arbitrary client SQL against the shared SQL login. No actual server deployment was performed.

- `CLIENT_API_CHANGES.md`: exact changes for the POS client and VB.NET sample.
- `API_Inventory.csv`: static scan of 255 action declarations (251 original business actions and 4 Auth actions). See public status per row. It is not a runtime Swagger export.
- `RAW_SQL_REVIEW_CANDIDATES.csv`: heuristic list of SQL-like input names (not exhaustive).
- `REVISION_STATIC_CHECKS.txt`: static preservation evidence; no SDK build in the editing environment.
- `CONTROL_REGISTRY_GRANT_TEMPLATE.sql`: one read-only Control registry login, DBA review required.
- `PUBLISH_NET10_LINUX.ps1`: CLI staging build; keeps the original net8 project and SDK pin unchanged.
- `PUBLIC_TEST_LOCAL.ps1`: read-only test sequence with final logout.

Historical documents (`README_NET8_HISTORY.md`, `README_STAGE1_HISTORY.md`, `PROJECT_REVIEW.md`, `STATIC_CHECKS.txt`, `TEST_SQL_LOGIN_TEMPLATE.sql`) describe previous revisions, not the current deployment instructions. .NET 8 is for temporary local development only.
