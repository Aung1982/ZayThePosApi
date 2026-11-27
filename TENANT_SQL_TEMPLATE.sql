-- TEMPLATE ONLY. Replace the password privately before running as a SQL administrator.
-- Do not reuse the shared login or sa. Use an isolated test DB for verification.
-- Check that this database contains data for only one customer (mPosReg1033).
USE [Ex_mPOS2021116_185158];
SELECT DISTINCT rKey FROM dbo.TblAccount;
SELECT DISTINCT rKey FROM dbo.TblStore;
GO
-- Review these results BEFORE executing the remaining statements.
USE [master];
GO
CREATE LOGIN [TharPosTenant_1033] WITH PASSWORD = N'<REPLACE_WITH_STRONG_PRIVATE_PASSWORD>',
    DEFAULT_DATABASE = [Ex_mPOS2021116_185158], CHECK_POLICY = ON;
GO
USE [Ex_mPOS2021116_185158];
GO
CREATE USER [TharPosTenant_1033] FOR LOGIN [TharPosTenant_1033];
ALTER ROLE [db_datareader] ADD MEMBER [TharPosTenant_1033];
ALTER ROLE [db_datawriter] ADD MEMBER [TharPosTenant_1033];
-- Review dbo procedures before granting EXECUTE; this is the original POS permission pattern.
GRANT EXECUTE ON SCHEMA::dbo TO [TharPosTenant_1033];
GO
USE [master];
GO
-- Read-only inspection as the administrator: verify database settings.
SELECT name, is_trustworthy_on, is_db_chaining_on FROM sys.databases
WHERE name IN (N'Ex_mPOS2021116_185158', N'Ex_mPOS20261125_1584', N'DBRegExPOS');
SELECT name, value_in_use FROM sys.configurations WHERE name = 'cross db ownership chaining';
GO
-- Connect in a separate SSMS window AS TharPosTenant_1033 and run these read-only checks:
-- SELECT ORIGINAL_LOGIN(), DB_NAME(), IS_SRVROLEMEMBER('sysadmin');
-- SELECT HAS_DBACCESS('Ex_mPOS2021116_185158') AS OwnDb,
--        HAS_DBACCESS('Ex_mPOS20261125_1584') AS OtherDb,
--        HAS_DBACCESS('DBRegExPOS') AS ControlDb;
-- Expected: OwnDb=1, OtherDb=0, ControlDb=0, sysadmin=0.
-- Verify ALL other customer DBs, roles and permissions, not only the example.
