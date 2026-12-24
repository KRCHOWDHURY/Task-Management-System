# Task Management System

A desktop-based Task Management System developed using **C# Windows Forms, .NET Framework 4.8, and Microsoft SQL Server**. The application allows users to register, authenticate, and manage their daily tasks through an interactive graphical interface.

---

## 1. Project Overview

The Task Management System provides a simple environment for users to organize and manage their tasks. It supports user registration, secure login, task creation, task updates, deletion, searching, and status management.

The application uses SQL Server for persistent data storage and Windows Forms for the graphical user interface.

## 2. Technologies Used

| Technology | Purpose |
|---|---|
| C# | Application development |
| Windows Forms | Graphical User Interface |
| .NET Framework 4.8 | Application framework |
| Microsoft SQL Server | Database management |
| ADO.NET | Database connectivity |
| Visual Studio | Development environment |
| SQL Server Management Studio | Database setup and management |

## 3. Main Features

- **User Registration:** Create a new user account.
- **User Authentication:** Sign in using registered credentials.
- **Password Security:** Password hashing using PBKDF2.
- **Task Creation:** Add new tasks with relevant information.
- **Task Display:** View existing tasks in a DataGridView.
- **Task Updating:** Modify existing task information.
- **Task Deletion:** Delete tasks with confirmation.
- **Task Searching:** Search and filter tasks.
- **Status Management:** Update task status.
- **User Logout:** Securely return to the login screen.

## 4. Database Structure

The application uses a SQL Server database named `TaskManagementDB`.

It contains two main tables:

| Table | Description |
|---|---|
| Users | Stores user account information |
| Tasks | Stores task information associated with users |

The database setup script is included in the repository:

`database_setup.sql`

Run this script using SQL Server Management Studio (SSMS) to create and initialize the database.

## 5. Application Screenshots

The following screenshots demonstrate the main functionalities of the application.

### 5.1 User Registration

**Sign Up Form**

![Sign Up Form](Screenshots/01-sign-up-form.png)

**Successful Registration**

![Sign Up Success](Screenshots/02-sign-up-success.png)

### 5.2 User Authentication

**Sign In Form**

![Sign In Form](Screenshots/03-sign-in-form.png)

**Successful Sign In**

![Sign In Success](Screenshots/04-sign-in-success.png)

### 5.3 Task Management

**Task Display – DataGridView**

![Task DataGridView](Screenshots/05-datagridview-read.png)

**Create New Task**

![Create Task](Screenshots/06-create-task.png)

**Update Existing Task**

![Update Task](Screenshots/07-update-task.png)

**Delete Confirmation**

![Delete Confirmation](Screenshots/08-delete-confirmation.png)

**Task List After Deletion**

![After Delete](Screenshots/09-after-delete.png)

### 5.4 User Logout

**Logout Confirmation**

![Logout Confirmation](Screenshots/10-logout-confirmation.png)

### 5.5 Database Verification

**Database Tables in SQL Server Management Studio**

![Database Tables](Screenshots/11-ssms-tables.png)

**Database Records**

![Database Rows](Screenshots/12-ssms-rows.png)

## 6. Requirements

Before running the application, ensure that you have:

- Windows operating system.
- Visual Studio with the .NET desktop development workload.
- .NET Framework 4.8 Developer Pack.
- Microsoft SQL Server Express.
- SQL Server Management Studio (SSMS).

## 7. Installation and Setup

Follow these steps to run the project on your computer.

### Step 1: Clone the Repository

```bash
git clone https://github.com/KRCHOWDHURY/Task-Management-System.git
```

Alternatively, download the repository as a ZIP file from GitHub.

### Step 2: Create the Database

1. Open SQL Server Management Studio.
2. Connect to your SQL Server instance.
3. Open the `database_setup.sql` file.
4. Execute the script by pressing `F5`.
5. Verify that the `TaskManagementDB` database and its tables have been created.

### Step 3: Configure the Database Connection

The connection string is located in:

`TaskManagementSystem/App.config`

Default connection string:

```xml
Data Source=.\SQLEXPRESS;
Initial Catalog=TaskManagementDB;
Integrated Security=True
```

If your SQL Server instance uses a different name, update the `Data Source` value accordingly.

### Step 4: Open the Project

1. Open `TaskManagementSystem.slnx` in Visual Studio.
2. If your Visual Studio version does not support `.slnx`, open `TaskManagementSystem/TaskManagementSystem.csproj` instead.
3. Allow Visual Studio to load the project.

### Step 5: Run the Application

Press `F5` or click **Start** in Visual Studio to build and run the application.

Register a new account using the Sign Up form or use the demonstration account provided in the project.

## 8. How to Use the Application

| Operation | Instructions |
|---|---|
| Register | Open Sign Up and create an account. |
| Sign In | Enter your registered username and password. |
| Add Task | Enter task information and click Add. |
| View Tasks | View available tasks in the DataGridView. |
| Update Task | Select a task, modify its information, and click Update. |
| Delete Task | Select a task, click Delete, and confirm. |
| Search Tasks | Enter a search term and apply the available status filter. |
| Change Status | Select a task, choose a different status, and click Update. |
| Logout | Click Logout and confirm. |

## 9. Project Structure

```text
TaskManagementSystem/
│
├── Screenshots/
│   ├── 01-sign-up-form.png
│   ├── 02-sign-up-success.png
│   ├── 03-sign-in-form.png
│   ├── 04-sign-in-success.png
│   ├── 05-datagridview-read.png
│   ├── 06-create-task.png
│   ├── 07-update-task.png
│   ├── 08-delete-confirmation.png
│   ├── 09-after-delete.png
│   ├── 10-logout-confirmation.png
│   ├── 11-ssms-tables.png
│   └── 12-ssms-rows.png
│
├── TaskManagementSystem/
│   ├── Properties/
│   ├── App.config
│   ├── DatabaseHelper.cs
│   ├── PasswordHelper.cs
│   ├── MainForm.cs
│   ├── SignInForm.cs
│   ├── SignUpForm.cs
│   ├── TaskItem.cs
│   ├── TaskManager.cs
│   ├── User.cs
│   ├── UserManager.cs
│   └── TaskManagementSystem.csproj
│
├── database_setup.sql
├── PROJECT_EXPLANATION.md
├── README.md
└── TaskManagementSystem.slnx
```

## 10. Additional Documentation

For more detailed information about the project, architecture, and implementation, refer to:

- `PROJECT_EXPLANATION.md` – Detailed project explanation.
- `database_setup.sql` – SQL database creation and initialization script.

---

**Project:** Task Management System  
**Language:** C#  
**Framework:** .NET Framework 4.8  
**Database:** Microsoft SQL Server  
**Interface:** Windows Forms