# To-Do List Application

A simple task management application built with C# Windows Forms (.NET Framework 4.8) and SQL Server.

## Features

- **User Authentication**: Secure login and registration system with password hashing (SHA-256)
- **Task Management**: 
  - Create new tasks with name, description, due date, and priority
  - View all your tasks sorted by completion status and due date
  - Edit existing tasks
  - Delete tasks
  - Quick toggle task completion with checkbox
  - View all incomplete tasks from all users
- **Priority Levels**: Set task priority from 1 (lowest) to 5 (highest)
- **Due Dates**: Assign due dates to track deadlines

## Technology Stack

- **Framework**: .NET Framework 4.8
- **UI**: Windows Forms
- **Database**: SQL Server Express (LocalDB)
- **Data Access**: ADO.NET with parameterized queries
- **Security**: SHA-256 password hashing

## Prerequisites

- Windows OS
- .NET Framework 4.8 or higher
- SQL Server Express (with instance `.\SQLEXPRESS`) or SQL Server

## Database Setup

### 1. Create Database

Create a new database named `todolist_db` on your SQL Server instance.

### 2. Create Tables

Run the following SQL scripts to set up the required tables:

```sql
-- Create Users table
CREATE TABLE Users (
    UserId INT PRIMARY KEY IDENTITY(1,1),
    Phone NVARCHAR(50) NOT NULL UNIQUE,
    FullName NVARCHAR(200) NOT NULL,
    PasswordHash NVARCHAR(100) NOT NULL
);

-- Create Tasks table
CREATE TABLE Tasks (
    TaskId INT PRIMARY KEY IDENTITY(1,1),
    TaskName NVARCHAR(200) NOT NULL,
    DueDate DATETIME NOT NULL,
    TaskDescription NVARCHAR(MAX),
    Priority INT NOT NULL DEFAULT 1,
    UserId INT NOT NULL,
    IsCompleted BIT NOT NULL DEFAULT 0,
    FOREIGN KEY (UserId) REFERENCES Users(UserId) ON DELETE CASCADE
);

-- Create indexes for better performance
CREATE INDEX IX_Tasks_UserId ON Tasks(UserId);
CREATE INDEX IX_Tasks_IsCompleted ON Tasks(IsCompleted);
CREATE INDEX IX_Tasks_DueDate ON Tasks(DueDate);
```

### 3. Migration from Recipe Book (If Applicable)

If you're migrating from the Family Recipe Book application, use this SQL script:

```sql
-- Rename Recipes table to Tasks
EXEC sp_rename 'Recipes', 'Tasks';

-- Rename columns
EXEC sp_rename 'Tasks.RecipeId', 'TaskId', 'COLUMN';
EXEC sp_rename 'Tasks.Title', 'TaskName', 'COLUMN';
EXEC sp_rename 'Tasks.CookingTimeMinutes', 'DueDate', 'COLUMN';
EXEC sp_rename 'Tasks.ShortDescription', 'TaskDescription', 'COLUMN';
EXEC sp_rename 'Tasks.Difficulty', 'Priority', 'COLUMN';
EXEC sp_rename 'Tasks.IsPublic', 'IsCompleted', 'COLUMN';

-- Drop unnecessary columns
ALTER TABLE Tasks DROP COLUMN CookingProcess;

-- Change DueDate column type to DATETIME if needed
ALTER TABLE Tasks ALTER COLUMN DueDate DATETIME NOT NULL;

-- Drop foreign key constraints and related tables
-- (Adjust FK names as needed)
ALTER TABLE Ingredients DROP CONSTRAINT FK_Ingredients_Recipes;
ALTER TABLE Comments DROP CONSTRAINT FK_Comments_Recipes;
ALTER TABLE Ratings DROP CONSTRAINT FK_Ratings_Recipes;
ALTER TABLE CookingHistory DROP CONSTRAINT FK_CookingHistory_Recipes;

DROP TABLE Ingredients;
DROP TABLE Comments;
DROP TABLE Ratings;
DROP TABLE CookingHistory;
DROP TABLE Units; -- If exists
```

### 4. Update Connection String

Edit the connection string in `DataBase.cs` to match your SQL Server configuration:

```csharp
private readonly SqlConnection _connection = new SqlConnection(
    @"Data Source=.\SQLEXPRESS;Initial Catalog=todolist_db;Integrated Security=True"
);
```

## Running the Application

1. Open the solution in Visual Studio 2019 or later
2. Ensure the database is set up correctly
3. Build the solution (F6)
4. Run the application (F5)

## Usage

### First Time Setup

1. Launch the application
2. Click "Register" (or the registration button)
3. Enter your phone number, full name, and password
4. Log in with your credentials

### Managing Tasks

- **My Tasks**: View and manage all your personal tasks
  - Click the checkbox to quickly mark tasks as complete/incomplete
  - Double-click a task to view details
  - Use Add/Edit/Delete buttons to manage tasks
  
- **All Tasks**: View incomplete tasks from all users

- **Create Task**: 
  - Enter task name (required)
  - Set due date using the date picker
  - Add optional description
  - Set priority (1-5)
  - Toggle completion status if needed

- **Edit Task**: Select a task and click Edit to modify its details

- **Delete Task**: Select a task and click Delete (requires confirmation)

## Project Structure

```
FamilyRecipeBook/
├── AddTaskForm.cs/Designer.cs/resx      - Form for adding new tasks
├── AllTaskForm.cs/Designer.cs/resx      - Form showing all users' tasks
├── AuthForm.cs/Designer.cs/resx         - Login form
├── AuthorizedUser.cs                    - Static class for current user info
├── DataBase.cs                          - Database connection management
├── Form1.cs/Designer.cs/resx            - Main menu form
├── MyTaskForm.cs/Designer.cs/resx       - Form for user's tasks
├── Program.cs                           - Application entry point
├── QueryToDataBase.cs                   - Database query execution
├── RegisterForm.cs/Designer.cs/resx     - User registration form
├── TaskForm.cs/Designer.cs/resx         - Task detail view
├── UpdateTaskForm.cs/Designer.cs/resx   - Form for editing tasks
└── FamilyRecipeBook.csproj              - Project file
```

## Security Notes

- Passwords are hashed using SHA-256 before storage
- SQL injection protection through parameterized queries (in QueryToDataBase helper methods)
- User authentication required for all task operations
- Tasks are isolated per user (users can only modify their own tasks)

## Known Limitations

- No password recovery mechanism
- No email notifications for due dates
- No task categories or tags
- Basic priority system (1-5 scale only)
- No task sharing or collaboration features

## Future Enhancements

- Add task categories/tags
- Implement recurring tasks
- Add email reminders for due dates
- Enable task sharing between users
- Add task search and filtering
- Implement task attachments
- Add activity log/history

## License

This project is provided as-is for educational and personal use.

## Support

For issues or questions, please create an issue in the GitHub repository.
