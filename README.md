# Task Management System

A C# Windows Forms application (.NET Framework 4.8) with SQL Server.
Users register, sign in, and manage tasks: add, view, search, update and delete.

## 1. Requirements

- Windows with Visual Studio (".NET desktop development" workload)
- .NET Framework 4.8 Developer Pack
- SQL Server Express and SQL Server Management Studio (SSMS)

## 2. Create the database

1. Open SSMS and connect to your server (normally `.\SQLEXPRESS`).
2. Open `database_setup.sql` and press **F5**.
3. The last two results should show 1 user and 7 tasks.

The script creates the database `TaskManagementDB` with the tables `Users` and
`Tasks`. Running it again does not delete existing data.

## 3. Connection string

It is stored in one place, `TaskManagementSystem/App.config`:

    Data Source=.\SQLEXPRESS;Initial Catalog=TaskManagementDB;Integrated Security=True

If your SQL Server has another name, change only `Data Source`.

## 4. Run

1. Open `TaskManagementSystem.slnx` in Visual Studio.
   If your Visual Studio version cannot open `.slnx`, open
   `TaskManagementSystem/TaskManagementSystem.csproj` instead.
2. Press **F5**.
3. Click **Sign Up** to create an account, or use the sample account:
   username `demo`, password `Demo@2026`.

## 5. Using the main window

| Action | How |
|---|---|
| Add | Fill in the fields and press **Add** |
| Update | Click a task, change the fields, press **Update** |
| Delete | Click a task, press **Delete**, confirm |
| Search | Type in **Search**; choose a status to filter the table |
| Change status | Click a task, choose another **Status**, press **Update** |
| Logout | Press **Logout** and confirm |

See `PROJECT_EXPLANATION.md` for the architecture.
