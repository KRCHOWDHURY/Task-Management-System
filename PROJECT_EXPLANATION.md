# Project Explanation

## Why task management?

Tasks have a natural workflow (Pending, In Progress, Completed). The entity
needs every CRUD operation, and it has clear validation rules.

## Architecture

| Part | Files | Job |
|---|---|---|
| Forms | `SignInForm`, `SignUpForm`, `MainForm` | Read input, show results and messages |
| Models | `TaskItem`, `FlexibleTask`, `DeadlineTask`, `User` | Hold data and check it |
| Data classes | `UserManager`, `TaskManager` | Run the SQL commands |
| Helpers | `DatabaseHelper`, `PasswordHelper` | Connection and password hashing |
| Configuration | `App.config` | Connection string |

Flow: Form -> Manager class -> `DatabaseHelper` -> SQL Server.

## OOP concepts used

- **Abstraction**: `TaskItem` is abstract; `DueDate` and `Note` are abstract.
- **Inheritance**: `FlexibleTask` and `DeadlineTask` extend `TaskItem`.
- **Polymorphism**: the table shows `Note` without checking the task type. A
  deadline task answers "Due in 2 day(s)", a flexible one "No deadline".
- **Encapsulation**: property setters reject invalid values.

## Database

- `Users`: UserId (identity, primary key), Username (unique), PasswordHash, PasswordSalt
- `Tasks`: TaskId (identity, primary key), Title, Description, AssignedTo,
  Priority, Status, DueDate, CreatedBy (foreign key to Users)

All signed-in users share the same task list. `CreatedBy` records who added a
task. `DueDate` is NULL for a flexible task. The same title cannot be given to
the same person twice with the same due date.

## Security

- Passwords are stored as PBKDF2-SHA256 hashes: 600,000 iterations and a random
  16-byte salt for each user.
- Every user value is sent with `SqlParameter`, so it cannot change the SQL.
- Connections, commands and readers are closed by `using` blocks.
- Sign-in gives one message for a wrong username or a wrong password.

## Major changes from the earlier lab project

- New entity, database, main window, task types, deadline rules and validation.
- New status filter, status summary and overdue marking.
- The connection string moved from three source files to `App.config`.
- Database code for accounts moved from the forms to `UserManager`.
- The confirm-password box is now masked; before, it showed plain text.
- Update and delete now use the identity key and report a missing record.
- The SQL script no longer contains computer-specific file paths or options
  that need the newest SQL Server.
- Closing the main window with X ends the program; Logout returns to sign-in.
- Text columns use NVARCHAR, so Bangla text can be stored.
- Unused references, empty event handlers and build output were removed.
