/* =====================================================================
   Smartphone Management System - optional sample data
   ---------------------------------------------------------------------
   Run AFTER schema.sql, from the repository root:
       sqlcmd -S .\SQLEXPRESS -E -C -I -i database\sample-data.sql

   Adds a few smartphone rows so the grid is not empty on first run
   (handy for screenshots). It does NOT create login accounts: register
   those through the app so their passwords are hashed properly.

   Safe to re-run: a row is skipped when its PhoneId already exists.
   ===================================================================== */

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET NOCOUNT ON;
GO
USE SmartphoneDB;
GO
INSERT INTO dbo.Smartphones (RecordType, PhoneId, Brand, Model, Price, OperatingSystem, CreatedBy, SourceApp)
SELECT N'PHONE', s.PhoneId, s.Brand, s.Model, s.Price, s.OperatingSystem, N'sample-data', N'sample-data.sql'
FROM (VALUES
    (N'SP-001', N'Samsung', N'Galaxy S24',    799.99, N'Android'),
    (N'SP-002', N'Apple',   N'iPhone 15',     829.00, N'iOS'),
    (N'SP-003', N'Google',  N'Pixel 8',       699.00, N'Android'),
    (N'SP-004', N'Huawei',  N'P60 Pro',       899.00, N'HarmonyOS'),
    (N'SP-005', N'Xiaomi',  N'Redmi Note 13', 249.99, N'Android')
) AS s (PhoneId, Brand, Model, Price, OperatingSystem)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Smartphones x WHERE x.PhoneId = s.PhoneId);

PRINT CONCAT(@@ROWCOUNT, N' sample smartphone(s) inserted.');
GO
