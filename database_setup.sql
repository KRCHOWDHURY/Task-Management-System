/*
    Task Management System - database setup
    Run this whole file in SQL Server Management Studio (press F5).
    It works on any SQL Server instance and can be run again safely:
    existing tables and data are not deleted.
*/
USE master;
GO

IF DB_ID(N'TaskManagementDB') IS NULL
    CREATE DATABASE TaskManagementDB;
GO

USE TaskManagementDB;
GO

-- Accounts. Only the PBKDF2-SHA256 hash and the salt are stored.
IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
    CREATE TABLE dbo.Users
    (
        UserId       INT IDENTITY(1,1) NOT NULL,
        Username     NVARCHAR(50)      NOT NULL,
        PasswordHash VARBINARY(32)     NOT NULL,
        PasswordSalt VARBINARY(16)     NOT NULL,

        CONSTRAINT PK_Users PRIMARY KEY (UserId),
        CONSTRAINT UQ_Users_Username UNIQUE (Username)
    );
GO

-- Main entity. DueDate is NULL for a flexible task (no deadline).
IF OBJECT_ID(N'dbo.Tasks', N'U') IS NULL
    CREATE TABLE dbo.Tasks
    (
        TaskId      INT IDENTITY(1,1) NOT NULL,
        Title       NVARCHAR(100)     NOT NULL,
        Description NVARCHAR(500)     NOT NULL,
        AssignedTo  NVARCHAR(100)     NOT NULL,
        Priority    NVARCHAR(10)      NOT NULL,
        Status      NVARCHAR(20)      NOT NULL,
        DueDate     DATE              NULL,
        CreatedBy   INT               NOT NULL,

        CONSTRAINT PK_Tasks PRIMARY KEY (TaskId),
        CONSTRAINT FK_Tasks_Users FOREIGN KEY (CreatedBy)
            REFERENCES dbo.Users (UserId),
        CONSTRAINT UQ_Tasks_Title_Person_Date
            UNIQUE (Title, AssignedTo, DueDate),
        CONSTRAINT CK_Tasks_Priority
            CHECK (Priority IN (N'Low', N'Medium', N'High')),
        CONSTRAINT CK_Tasks_Status
            CHECK (Status IN (N'Pending', N'In Progress', N'Completed'))
    );
GO

-- Sample account (see README.md for its password)
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = N'demo')
    INSERT INTO dbo.Users (Username, PasswordHash, PasswordSalt)
    VALUES
    (
        N'demo',
        0x4940E5112CE5A025F9ACF4B2E5F47BD2AD775148A9E39C94C89D822E2E64B341,
        0x5C1E9A4477D2B06F83AA10C9E4F7352B
    );
GO

-- Sample tasks. Due dates are counted from the day the script is run.
IF NOT EXISTS (SELECT 1 FROM dbo.Tasks)
BEGIN
    DECLARE @Today DATE = CAST(GETDATE() AS DATE);
    DECLARE @DemoUserId INT =
        (SELECT UserId FROM dbo.Users WHERE Username = N'demo');

    INSERT INTO dbo.Tasks
        (Title, Description, AssignedTo, Priority, Status, DueDate, CreatedBy)
    VALUES
        (N'Prepare project proposal', N'Write the problem statement and the main features.', N'Rahim', N'High', N'Completed', DATEADD(DAY, -5, @Today), @DemoUserId),
        (N'Design database tables', N'Draw the tables and choose the data types.', N'Karim', N'High', N'In Progress', DATEADD(DAY, 2, @Today), @DemoUserId),
        (N'Create login screen', N'Sign-up and sign-in forms with validation.', N'Nusrat', N'Medium', N'In Progress', DATEADD(DAY, 4, @Today), @DemoUserId),
        (N'Submit lab report', N'Print the report and submit it to the course teacher.', N'Rahim', N'High', N'Pending', DATEADD(DAY, -1, @Today), @DemoUserId),
        (N'Prepare presentation slides', N'Ten slides with screenshots of the application.', N'Tania', N'Medium', N'Pending', DATEADD(DAY, 7, @Today), @DemoUserId),
        (N'Read the C# reference book', N'Chapters on classes, inheritance and exceptions.', N'Karim', N'Low', N'Pending', NULL, @DemoUserId),
        (N'Organize project files', N'Remove old files and rename the folders.', N'Tania', N'Low', N'Completed', NULL, @DemoUserId);
END
GO

SELECT COUNT(*) AS TotalUsers FROM dbo.Users;
SELECT COUNT(*) AS TotalTasks FROM dbo.Tasks;
GO
