/* =====================================================================
   Smartphone Management System - Database Schema
   ---------------------------------------------------------------------
   Engine   : Microsoft SQL Server (developed on SQL Server Express,
              instance .\SQLEXPRESS)
   Database : SmartphoneDB
   Table    : dbo.Smartphones - the ONE table shared by both apps:
                src/LoginAndRegister   (login, register, smartphones)
                src/SmartphoneManager  (smartphones only)

   Run from the repository root:
       sqlcmd -S .\SQLEXPRESS -E -C -I -i database\schema.sql
   or open this file in SSMS / Visual Studio and press Execute.

   The script is idempotent: it creates the database and the table only
   if they do not exist yet, so running it again is safe and never
   drops or changes existing data.
   ===================================================================== */

/* ---------------------------------------------------------------------
   ER overview
   ---------------------------------------------------------------------
   Single-table design: one physical table holds two kinds of record,
   told apart by the RecordType column.

   dbo.Smartphones
     RecordId   INT IDENTITY  PRIMARY KEY
     RecordType 'PHONE' | 'USER'

     RecordType = 'PHONE'  (smartphone entries)
       PhoneId          unique, required
       Brand, Model     required
       Price            DECIMAL(10,2), must be >= 0
       OperatingSystem  Android | iOS | HarmonyOS | Other (set by the UI)

     RecordType = 'USER'   (login accounts)
       Username         unique, required
       PasswordHash     PBKDF2-SHA256, Base64 (never plain text)
       PasswordSalt     random 16-byte salt, Base64

     Audit columns (both record types)
       CreatedBy        who wrote the row
       SourceApp        'Login and Register' | 'EmployeeDetails'
       CreatedAt        set by the database on insert
       UpdatedAt        set by the app on update

   Relationships: there are no foreign keys. A PHONE row's CreatedBy
   holds the username of the person who added it: the logged-in USER
   when the phone was added through Login and Register, or the Windows
   user name when SmartphoneManager is run on its own. This is a
   logical link only; the database does not enforce it.

   CK_Smartphones_Shape guarantees that a PHONE row never carries login
   data and a USER row never carries phone data.
   --------------------------------------------------------------------- */

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO
IF DB_ID(N'SmartphoneDB') IS NULL
    CREATE DATABASE SmartphoneDB;
GO
USE SmartphoneDB;
GO
IF OBJECT_ID(N'dbo.Smartphones', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Smartphones
    (
        RecordId        INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Smartphones PRIMARY KEY,
        RecordType      NVARCHAR(10)  NOT NULL CONSTRAINT DF_Smartphones_RecordType DEFAULT (N'PHONE'),
        -- smartphone fields
        PhoneId         NVARCHAR(50)  NULL,
        Brand           NVARCHAR(100) NULL,
        Model           NVARCHAR(100) NULL,
        Price           DECIMAL(10,2) NULL,
        OperatingSystem NVARCHAR(20)  NULL,
        -- login / register fields
        Username        NVARCHAR(50)  NULL,
        PasswordHash    NVARCHAR(128) NULL,
        PasswordSalt    NVARCHAR(64)  NULL,
        -- audit fields (who / which app wrote the row)
        CreatedBy       NVARCHAR(50)  NULL,
        SourceApp       NVARCHAR(50)  NOT NULL,
        CreatedAt       DATETIME2(0)  NOT NULL CONSTRAINT DF_Smartphones_CreatedAt DEFAULT (SYSDATETIME()),
        UpdatedAt       DATETIME2(0)  NULL,
        CONSTRAINT CK_Smartphones_RecordType CHECK (RecordType IN (N'PHONE', N'USER')),
        CONSTRAINT CK_Smartphones_Price CHECK (Price IS NULL OR Price >= 0),
        CONSTRAINT CK_Smartphones_Shape CHECK (
            (RecordType = N'PHONE' AND PhoneId IS NOT NULL AND Brand IS NOT NULL AND Model IS NOT NULL AND Username IS NULL)
         OR (RecordType = N'USER'  AND Username IS NOT NULL AND PasswordHash IS NOT NULL AND PasswordSalt IS NOT NULL AND PhoneId IS NULL))
    );

    CREATE UNIQUE INDEX UX_Smartphones_PhoneId  ON dbo.Smartphones (PhoneId)  WHERE PhoneId  IS NOT NULL;
    CREATE UNIQUE INDEX UX_Smartphones_Username ON dbo.Smartphones (Username) WHERE Username IS NOT NULL;
END
GO
