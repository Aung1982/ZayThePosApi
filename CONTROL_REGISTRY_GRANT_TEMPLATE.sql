-- Optional deployment template for a dedicated read-only login. DBA must review.
-- Do not run now. Replace placeholder with a strong generated password privately.
-- Never paste the real password into chat or commit it to source control.
USE [master];
GO
CREATE LOGIN [TharPosRegistryReader] WITH PASSWORD = '<GENERATE_STRONG_PASSWORD>', CHECK_POLICY = ON;
GO
USE [DBRegExPOS];
GO
CREATE USER [TharPosRegistryReader] FOR LOGIN [TharPosRegistryReader];
GO
GRANT SELECT ON OBJECT::dbo.TblRegistration (RegKey, DBName, HostApi, Registed) TO [TharPosRegistryReader];
GO
-- Test read access and confirm no broader permissions through roles/public.
-- No INSERT, UPDATE, DELETE, db_datareader, db_datawriter or db_owner grants needed.
