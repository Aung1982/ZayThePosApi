-- TEMPLATE ONLY. Run on a non-production test SQL instance with a disposable/scrubbed test DB.
-- Replace both placeholders. Do NOT grant access to live customer or control databases.
USE [master];
GO
CREATE LOGIN [TharPosApiUser] WITH PASSWORD = 'REPLACE_WITH_UNIQUE_STRONG_TEST_PASSWORD', CHECK_POLICY = ON;
GO
USE [REPLACE_WITH_ISOLATED_TEST_DATABASE];
GO
CREATE USER [TharPosApiUser] FOR LOGIN [TharPosApiUser];
ALTER ROLE [db_datareader] ADD MEMBER [TharPosApiUser];
ALTER ROLE [db_datawriter] ADD MEMBER [TharPosApiUser];
-- Review necessary procedure definitions before granting EXECUTE individually.
-- GRANT EXECUTE ON OBJECT::dbo.YourReviewedProcedure TO [TharPosApiUser];
GO
-- No sysadmin, db_owner or cross-database grants. The source still executes caller-provided SQL.
