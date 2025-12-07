-- Migration Script: Family Recipe Book to To-Do List Application
-- This script migrates the Recipes table to Tasks table and removes related features

-- IMPORTANT: Backup your database before running this script!

USE todolist_db;
GO

-- Step 1: Drop foreign key constraints on related tables
IF EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Ingredients_Recipes')
    ALTER TABLE Ingredients DROP CONSTRAINT FK_Ingredients_Recipes;

IF EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Comments_Recipes')
    ALTER TABLE Comments DROP CONSTRAINT FK_Comments_Recipes;

IF EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Ratings_Recipes')
    ALTER TABLE Ratings DROP CONSTRAINT FK_Ratings_Recipes;

IF EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_CookingHistory_Recipes')
    ALTER TABLE CookingHistory DROP CONSTRAINT FK_CookingHistory_Recipes;

-- Step 2: Drop related tables (Ingredients, Comments, Ratings, CookingHistory)
DROP TABLE IF EXISTS Ingredients;
DROP TABLE IF EXISTS Comments;
DROP TABLE IF EXISTS Ratings;
DROP TABLE IF EXISTS CookingHistory;
DROP TABLE IF EXISTS Units; -- If exists

-- Step 3: Create new Tasks table with correct structure
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Tasks')
BEGIN
    -- If Recipes table exists, rename it first
    IF EXISTS (SELECT * FROM sys.tables WHERE name = 'Recipes')
    BEGIN
        EXEC sp_rename 'Recipes', 'Tasks';
    END
    ELSE
    BEGIN
        -- Create Tasks table from scratch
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
    END
END

-- Step 4: Rename columns if migrating from Recipes
IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'RecipeId')
    EXEC sp_rename 'Tasks.RecipeId', 'TaskId', 'COLUMN';

IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'Title')
    EXEC sp_rename 'Tasks.Title', 'TaskName', 'COLUMN';

IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'CookingTimeMinutes')
BEGIN
    -- For migration: Convert CookingTimeMinutes to DueDate
    -- Add temporary DueDate column if it doesn't exist
    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'DueDate')
    BEGIN
        ALTER TABLE Tasks ADD DueDate DATETIME NULL;
        
        -- Set DueDate to current date + cooking time in days (rough conversion)
        UPDATE Tasks 
        SET DueDate = DATEADD(day, CookingTimeMinutes / 1440.0, GETDATE())
        WHERE CookingTimeMinutes IS NOT NULL;
        
        -- For tasks without cooking time, set to tomorrow
        UPDATE Tasks 
        SET DueDate = DATEADD(day, 1, GETDATE())
        WHERE DueDate IS NULL;
        
        ALTER TABLE Tasks ALTER COLUMN DueDate DATETIME NOT NULL;
    END
    
    -- Drop old CookingTimeMinutes column
    ALTER TABLE Tasks DROP COLUMN CookingTimeMinutes;
END

IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'ShortDescription')
    EXEC sp_rename 'Tasks.ShortDescription', 'TaskDescription', 'COLUMN';

IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'Difficulty')
    EXEC sp_rename 'Tasks.Difficulty', 'Priority', 'COLUMN';

IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'IsPublic')
    EXEC sp_rename 'Tasks.IsPublic', 'IsCompleted', 'COLUMN';

-- Step 5: Drop unnecessary columns
IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'CookingProcess')
    ALTER TABLE Tasks DROP COLUMN CookingProcess;

-- Step 6: Ensure all required columns exist with correct types
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'TaskId')
    ALTER TABLE Tasks ADD TaskId INT NOT NULL IDENTITY(1,1) PRIMARY KEY;

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'TaskName')
    ALTER TABLE Tasks ADD TaskName NVARCHAR(200) NOT NULL DEFAULT '';

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'DueDate')
    ALTER TABLE Tasks ADD DueDate DATETIME NOT NULL DEFAULT GETDATE();

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'TaskDescription')
    ALTER TABLE Tasks ADD TaskDescription NVARCHAR(MAX);

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'Priority')
    ALTER TABLE Tasks ADD Priority INT NOT NULL DEFAULT 1;

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'UserId')
    ALTER TABLE Tasks ADD UserId INT NOT NULL DEFAULT 1;

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Tasks') AND name = 'IsCompleted')
    ALTER TABLE Tasks ADD IsCompleted BIT NOT NULL DEFAULT 0;

-- Step 7: Create indexes for better performance
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Tasks_UserId' AND object_id = OBJECT_ID('Tasks'))
    CREATE INDEX IX_Tasks_UserId ON Tasks(UserId);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Tasks_IsCompleted' AND object_id = OBJECT_ID('Tasks'))
    CREATE INDEX IX_Tasks_IsCompleted ON Tasks(IsCompleted);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Tasks_DueDate' AND object_id = OBJECT_ID('Tasks'))
    CREATE INDEX IX_Tasks_DueDate ON Tasks(DueDate);

-- Step 8: Ensure Users table exists
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Users')
BEGIN
    CREATE TABLE Users (
        UserId INT PRIMARY KEY IDENTITY(1,1),
        Phone NVARCHAR(50) NOT NULL UNIQUE,
        FullName NVARCHAR(200) NOT NULL,
        PasswordHash NVARCHAR(100) NOT NULL
    );
    
    -- Insert a default user for testing (password: "test123" hashed with SHA256)
    INSERT INTO Users (Phone, FullName, PasswordHash)
    VALUES ('1234567890', 'Test User', 'ecd71870d1963316a97e3ac3408c9835ad8cf0f3c1bc703527c30265534f75ae');
END

-- Step 9: Ensure foreign key constraint exists
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Tasks_Users')
BEGIN
    ALTER TABLE Tasks
    ADD CONSTRAINT FK_Tasks_Users
    FOREIGN KEY (UserId) REFERENCES Users(UserId) ON DELETE CASCADE;
END

PRINT 'Migration completed successfully!';
PRINT 'Database schema has been updated from Recipe Book to To-Do List application.';
GO
