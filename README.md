# Smartphone Management System

![C#](https://img.shields.io/badge/C%23-WinForms-512BD4)
![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.8%20%7C%204.7.2-blue)
![SQL Server](https://img.shields.io/badge/SQL%20Server-Express-CC2927)
![Platform](https://img.shields.io/badge/platform-Windows-0078D6)
![License](https://img.shields.io/badge/license-Apache%202.0-green)

A Windows desktop application, written in C# (WinForms) on SQL Server, for keeping a
catalogue of smartphones: add, view, update and delete devices behind a secure
login. It started life as a small **"Employee Details"** CRUD project and was
redesigned into a smartphone management tool.

---

## Table of contents

- [Overview](#overview)
- [From "Employee Details" to Smartphone Management](#from-employee-details-to-smartphone-management)
- [Features](#features)
- [Architecture](#architecture)
- [Tech stack](#tech-stack)
- [Screenshots](#screenshots)
- [Database](#database)
- [Getting started](#getting-started)
- [Usage](#usage)
- [Project structure](#project-structure)
- [Troubleshooting](#troubleshooting)
- [Roadmap](#roadmap)
- [License](#license)

---

## Overview

The repository contains **two Windows Forms apps that share one SQL Server
database**:

| App | Folder | What it opens | Target framework | Use it when |
| --- | --- | --- | --- | --- |
| **Login and Register** | `src/LoginAndRegister` | Login screen → Smartphone Management window | .NET Framework 4.7.2 | You want the full experience with user accounts |
| **SmartphoneManager** (assembly `EmployeeDetails`) | `src/SmartphoneManager` | Smartphone Management window directly | .NET Framework 4.8 | Quick access or demos without logging in |

Both apps read and write the same table, `SmartphoneDB.dbo.Smartphones`, so a
phone added in one app shows up immediately in the other.

## From "Employee Details" to Smartphone Management

The project began as **Employee Details**, a single-form CRUD app for staff
records. The same structure (one form, one data class, one table) was kept and
redesigned around smartphones, with security and data-quality improvements
added along the way.

| | Employee Details (before) | Smartphone Management System (now) |
| --- | --- | --- |
| Data class | `Employee.cs` | `Smartphone.cs` (+ `UserAccount.cs`) |
| Table | `Emp_details` (EmpId, EmpName, EmpAge, EmpContact, EmpGender) | `dbo.Smartphones` (PhoneId, Brand, Model, Price, OperatingSystem, plus accounts and audit columns) |
| Database server | `(localdb)\MSSQLLocalDB`, database `dbEmployeeDetails` | `.\SQLEXPRESS`, database `SmartphoneDB` |
| Access control | None | Register and login, passwords stored as salted PBKDF2-SHA256 hashes |
| Validation | Minimal | Required fields, non-negative price, unique Phone ID, confirmation before delete |
| SQL parameters | `AddWithValue` (types guessed) | Explicitly typed parameters (`NVarChar(50)`, `Decimal(10,2)`, ...) |
| Data integrity | Primary key only | Primary key, CHECK constraints, filtered unique indexes |
| Audit trail | None | Who added each row, from which app, when created, when last updated |

The project file and namespace of the CRUD app are still called
`EmployeeDetails`, which keeps that history visible in the code.

## Features

### Smartphone management (both apps)

- **Create, read, update, delete**: the **Add**, **Update**, **Delete** and **Clear** buttons work on a Phone ID, Brand, Model, Price and OS form.
- **Live grid**: every phone is listed in a data grid that refreshes after each change.
- **Click to edit**: click a row header (the grey cell at the left of a row) to load that phone into the form.
- **Input validation**: Phone ID, Brand and Model are required. Price must be a valid, non-negative number. The OS is chosen from a drop-down (Android, iOS, HarmonyOS, Other).
- **Duplicate protection**: a second phone with an existing Phone ID is rejected with a clear message, backed by a unique index in the database.
- **Safe delete**: the app asks for confirmation before it deletes anything.
- **Device audit trail**: the grid shows who entered each phone (*Entered By*), which app wrote it (*Source App*), and its *Created At* / *Updated At* timestamps.

### User accounts (Login and Register app)

- **Registration** with username, password and password confirmation. Usernames are unique and limited to 50 characters.
- **Secure password storage**: passwords are hashed with PBKDF2-SHA256 (100,000 iterations, random 16-byte salt per user) and checked with a constant-time comparison. Plain-text passwords are never stored.
- **Login** opens the Smartphone Management window and records the logged-in user as *Entered By* on every phone they add.
- **Show password** toggle, **Clear** and **Back to login** shortcuts.

### Database integration

- ADO.NET (`System.Data.SqlClient`). Every query is parameterized, so user input is never concatenated into SQL.
- One named connection string, `SmartphoneDB`, in each app's `App.config`.
- Rules enforced by the database as well as the app (CHECK constraints, unique indexes), so invalid data is rejected even if it is written by another tool.
- An idempotent setup script, [`database/schema.sql`](database/schema.sql), plus optional [`database/sample-data.sql`](database/sample-data.sql).

## Architecture

```mermaid
flowchart LR
    U([User]) --> L["Login and Register app<br/>frmLogin / frmRegister"]
    L -- "login OK" --> F["Smartphone Management window<br/>Form1"]
    U --> S["SmartphoneManager app<br/>Form1 only"]
    L -- "UserAccount.cs<br/>USER rows" --> DB[("SQL Server Express<br/>SmartphoneDB.dbo.Smartphones")]
    F -- "Smartphone.cs<br/>PHONE rows" --> DB
    S -- "Smartphone.cs<br/>PHONE rows" --> DB
```

- **UI layer**: WinForms forms (`frmLogin`, `frmRegister`, `Form1`).
- **Data layer**: `Smartphone.cs` (phone CRUD) and `UserAccount.cs` (register, authenticate). Each opens a short-lived `SqlConnection` per operation.
- **Database**: one SQL Server table with two record types (see [Database](#database)).

## Tech stack

| Layer | Technology |
| --- | --- |
| Language | C# |
| UI | Windows Forms |
| Runtime | .NET Framework 4.8 / 4.7.2 |
| Data access | ADO.NET, `System.Data.SqlClient` |
| Database | Microsoft SQL Server Express |
| Password hashing | PBKDF2-SHA256 (`Rfc2898DeriveBytes`) |
| IDE | Visual Studio (Community edition is enough) |

## Screenshots

> The image files live in the [`screenshots/`](screenshots/) folder. See
> [`screenshots/README.md`](screenshots/README.md) for the exact file names and
> how to capture them. Until the PNG files are added, the images below show as
> broken links.

### Login

![Login screen](screenshots/01-login.png)

### Create an account

![Registration screen](screenshots/02-register.png)

### Smartphone list

![Smartphone Management System main window](screenshots/03-smartphone-list.png)

### Adding a smartphone

![Adding a new smartphone](screenshots/04-add-smartphone.png)

### Editing and deleting

![Editing and deleting a smartphone](screenshots/05-edit-delete.png)

### Database table

![dbo.Smartphones table in SQL Server](screenshots/06-database.png)

## Database

The full, commented script is in **[`database/schema.sql`](database/schema.sql)**.

### Design

The system uses a **single-table design**: `dbo.Smartphones` stores both
smartphones (`RecordType = 'PHONE'`) and login accounts (`RecordType = 'USER'`).
A CHECK constraint makes sure each row carries only the columns for its type.

```mermaid
erDiagram
    SMARTPHONES {
        int RecordId PK "identity"
        nvarchar RecordType "PHONE or USER"
        nvarchar PhoneId UK "PHONE rows"
        nvarchar Brand "PHONE rows"
        nvarchar Model "PHONE rows"
        decimal Price "PHONE rows, 0 or more"
        nvarchar OperatingSystem "PHONE rows"
        nvarchar Username UK "USER rows"
        nvarchar PasswordHash "USER rows"
        nvarchar PasswordSalt "USER rows"
        nvarchar CreatedBy "audit"
        nvarchar SourceApp "audit"
        datetime2 CreatedAt "audit"
        datetime2 UpdatedAt "audit"
    }
```

### Columns

| Column | Type | Null | Used by | Notes |
| --- | --- | --- | --- | --- |
| `RecordId` | `INT IDENTITY` | No | all | Primary key |
| `RecordType` | `NVARCHAR(10)` | No | all | `PHONE` or `USER`, default `PHONE` |
| `PhoneId` | `NVARCHAR(50)` | Yes | PHONE | Unique when present |
| `Brand` | `NVARCHAR(100)` | Yes | PHONE | Required for phones |
| `Model` | `NVARCHAR(100)` | Yes | PHONE | Required for phones |
| `Price` | `DECIMAL(10,2)` | Yes | PHONE | Must be ≥ 0 |
| `OperatingSystem` | `NVARCHAR(20)` | Yes | PHONE | Android, iOS, HarmonyOS, Other |
| `Username` | `NVARCHAR(50)` | Yes | USER | Unique when present |
| `PasswordHash` | `NVARCHAR(128)` | Yes | USER | PBKDF2-SHA256, Base64 |
| `PasswordSalt` | `NVARCHAR(64)` | Yes | USER | Random salt, Base64 |
| `CreatedBy` | `NVARCHAR(50)` | Yes | all | Who wrote the row |
| `SourceApp` | `NVARCHAR(50)` | No | all | `Login and Register` or `EmployeeDetails` |
| `CreatedAt` | `DATETIME2(0)` | No | all | Defaults to `SYSDATETIME()` |
| `UpdatedAt` | `DATETIME2(0)` | Yes | PHONE | Set on update |

### Constraints and indexes

| Name | Kind | Rule |
| --- | --- | --- |
| `PK_Smartphones` | Primary key | `RecordId` |
| `CK_Smartphones_RecordType` | Check | `RecordType` is `PHONE` or `USER` |
| `CK_Smartphones_Price` | Check | `Price` is null or ≥ 0 |
| `CK_Smartphones_Shape` | Check | A PHONE row needs PhoneId, Brand and Model and no Username. A USER row needs Username, PasswordHash and PasswordSalt and no PhoneId. |
| `UX_Smartphones_PhoneId` | Filtered unique index | No two phones share a Phone ID |
| `UX_Smartphones_Username` | Filtered unique index | No two accounts share a username |

**Relationships:** there are no foreign keys. A phone's `CreatedBy` holds the
username of the person who added it: the logged-in user in the Login and
Register app, or the Windows user name in SmartphoneManager. This link is
logical only and is not enforced by the database.

## Getting started

### Prerequisites

- Windows 10 or 11
- [Visual Studio](https://visualstudio.microsoft.com/) 2019 or later (Community is free) with the **.NET desktop development** workload, which includes the .NET Framework 4.7.2 and 4.8 targeting packs
- [SQL Server Express](https://www.microsoft.com/sql-server/sql-server-downloads) with an instance named `SQLEXPRESS` (the installer's default), or any other SQL Server instance (see [Configuration](#4-configure-the-connection-string-optional))
- `sqlcmd` (installed with SQL Server) or [SQL Server Management Studio](https://learn.microsoft.com/sql/ssms/download-sql-server-management-studio-ssms)
- [Git](https://git-scm.com/download/win)

### 1. Clone the repository

```powershell
git clone https://github.com/<your-username>/Smartphone-Management-System.git
cd Smartphone-Management-System
```

### 2. Create the database

```powershell
sqlcmd -S .\SQLEXPRESS -E -C -I -i database\schema.sql
```

`-E` uses your Windows login, `-C` trusts the local server certificate and
`-I` turns on quoted identifiers. If your `sqlcmd` doesn't recognise `-C`,
leave it out.

**Using SSMS instead:** connect to `.\SQLEXPRESS`, open
`database/schema.sql`, and click **Execute**.

The script is safe to run more than once. It only creates what is missing.

### 3. Load sample data (optional)

```powershell
sqlcmd -S .\SQLEXPRESS -E -C -I -i database\sample-data.sql
```

This adds five example phones. User accounts are not seeded: create them
through the **Create Account** screen so their passwords are hashed.

### 4. Configure the connection string (optional)

Skip this step if you use `.\SQLEXPRESS`. Otherwise, edit the `SmartphoneDB`
connection string in **both** config files:

- `src/LoginAndRegister/App.config`
- `src/SmartphoneManager/App.config`

```xml
<connectionStrings>
  <add name="SmartphoneDB"
       connectionString="Data Source=.\SQLEXPRESS;Initial Catalog=SmartphoneDB;Integrated Security=True;Connect Timeout=30;Encrypt=False;"
       providerName="System.Data.SqlClient"/>
</connectionStrings>
```

| Your SQL Server | `Data Source=` value |
| --- | --- |
| SQL Server Express (default) | `.\SQLEXPRESS` |
| LocalDB | `(localdb)\MSSQLLocalDB` |
| Full SQL Server, default instance | `.` or `localhost` |

> **Never commit passwords.** The default connection string uses Windows
> authentication, so it contains no secrets. If you switch to a SQL login
> (`User ID=...;Password=...`), keep that change out of Git.

### 5. Build and run

**In Visual Studio**

1. Open `SmartphoneManagementSystem.sln`.
2. In Solution Explorer, right-click **Login and Register** and choose **Set as Startup Project**. Choose **EmployeeDetails** instead to open the smartphone window without logging in.
3. Press **F5**.

**From the command line**

```powershell
$msbuild = & "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe" -latest -find "MSBuild\**\Bin\MSBuild.exe" | Select-Object -First 1
& $msbuild SmartphoneManagementSystem.sln /p:Configuration=Release
& ".\src\LoginAndRegister\bin\Release\Login and Register.exe"
```

The standalone app builds to `src\SmartphoneManager\bin\Release\EmployeeDetails.exe`.

## Usage

1. **Create an account**: on the login screen click **Create Account**, enter a username and the password twice, then click **REGISTER**.
2. **Log in**: click **Back to LOGIN**, enter your details and click **LOGIN**. The Smartphone Management System window opens.
3. **Add a phone**: fill in Phone ID, Brand, Model, Price and OS, then click **Add**.
4. **Edit a phone**: click the row header of a phone in the grid to load it, change the fields, then click **Update**. The Phone ID identifies which phone is updated.
5. **Delete a phone**: load it (or type its Phone ID), click **Delete**, and confirm.
6. **Clear** empties the form.

## Project structure

```text
Smartphone-Management-System/
├── SmartphoneManagementSystem.sln   # Opens both apps in Visual Studio
├── README.md
├── LICENSE
├── .gitignore                       # Ignores bin/, obj/, .vs/, zips, local secrets
├── .gitattributes
├── database/
│   ├── schema.sql                   # Creates SmartphoneDB and dbo.Smartphones
│   └── sample-data.sql              # Optional demo phones
├── screenshots/
│   └── README.md                    # Which PNG files to add here
└── src/
    ├── LoginAndRegister/            # Login-first app (.NET Framework 4.7.2)
    │   ├── frmLogin.cs              # Login screen (startup form)
    │   ├── frmRegister.cs           # Create-account screen
    │   ├── Form1.cs                 # Smartphone Management window
    │   ├── Smartphone.cs            # Phone CRUD (ADO.NET)
    │   ├── UserAccount.cs           # Register / authenticate, PBKDF2 hashing
    │   ├── frmDashboard.cs          # Leftover from the original login template (not used)
    │   ├── Program.cs
    │   └── App.config               # SmartphoneDB connection string
    └── SmartphoneManager/           # Standalone CRUD app, ex-"Employee Details" (.NET Framework 4.8)
        ├── EmployeeDetails.csproj
        ├── Form1.cs                 # Smartphone Management window
        ├── Smartphone.cs            # Phone CRUD (ADO.NET)
        ├── Program.cs
        └── App.config               # SmartphoneDB connection string
```

## Troubleshooting

| Problem | Fix |
| --- | --- |
| *"A network-related or instance-specific error occurred..."* | SQL Server isn't running, or the instance name differs. Check with `Get-Service 'MSSQL$SQLEXPRESS'` and start it with `Start-Service 'MSSQL$SQLEXPRESS'` (as administrator), or update `Data Source` in both `App.config` files. |
| *"Cannot open database 'SmartphoneDB'"* | The database doesn't exist yet. Run `database/schema.sql`. |
| *"Invalid object name 'dbo.Smartphones'"* | Same fix: run `database/schema.sql`. |
| `sqlcmd: '-C': Unknown Option` | You have an older `sqlcmd`. Run the command without `-C`. |
| Build error about a missing .NET Framework 4.7.2 / 4.8 reference assembly | Open the Visual Studio Installer → **Modify** → **Individual components** and install the matching **.NET Framework targeting pack**. |
| "A smartphone with this Phone ID already exists." | Phone IDs must be unique. Use **Update** to change an existing phone. |

## Roadmap

Ideas for future versions:

- [ ] Search and filter phones by brand, model, OS or price range
- [ ] Stock quantity and inventory status per device
- [ ] Merge the duplicated `Smartphone.cs` / `Form1.cs` into a shared class library used by both apps
- [ ] Remove the unused `frmDashboard` template form
- [ ] Logout button and role-based access (admin and viewer)
- [ ] Export the phone list to CSV or Excel

## License

Distributed under the **Apache License 2.0**. See [`LICENSE`](LICENSE). The
license file came with the original open-source *Login and Register*
template this project builds on.
