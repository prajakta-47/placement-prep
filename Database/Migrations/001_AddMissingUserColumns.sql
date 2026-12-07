-- ==============================================================================
-- Migration 001: Add Missing Columns to Users Table
-- Purpose: Add EnrollmentId, AccountStatus, LastActiveAt columns for UserRepositoryDb compatibility
-- Run AFTER PlacementPrep_Schema.sql
-- Safe: Does not delete data or recreate tables
-- ==============================================================================

USE PlacementPrepDB;
GO

-- 1. Add EnrollmentId column (for student enrollment tracking)
IF NOT EXISTS (
    SELECT 1 FROM sys.columns 
    WHERE object_id = OBJECT_ID('dbo.Users') AND name = 'EnrollmentId'
)
BEGIN
    ALTER TABLE dbo.Users 
    ADD [EnrollmentId] NVARCHAR(50) NULL;
    PRINT 'Added EnrollmentId column to dbo.Users';
END
ELSE
BEGIN
    PRINT 'EnrollmentId column already exists in dbo.Users';
END
GO

-- 2. Add AccountStatus column (for account lifecycle management)
IF NOT EXISTS (
    SELECT 1 FROM sys.columns 
    WHERE object_id = OBJECT_ID('dbo.Users') AND name = 'AccountStatus'
)
BEGIN
    ALTER TABLE dbo.Users 
    ADD [AccountStatus] NVARCHAR(50) NOT NULL DEFAULT 'Active';
    PRINT 'Added AccountStatus column to dbo.Users with default Active';
END
ELSE
BEGIN
    PRINT 'AccountStatus column already exists in dbo.Users';
END
GO

-- 3. Add LastActiveAt column (for last login/activity tracking)
IF NOT EXISTS (
    SELECT 1 FROM sys.columns 
    WHERE object_id = OBJECT_ID('dbo.Users') AND name = 'LastActiveAt'
)
BEGIN
    ALTER TABLE dbo.Users 
    ADD [LastActiveAt] DATETIME NULL;
    PRINT 'Added LastActiveAt column to dbo.Users';
END
ELSE
BEGIN
    PRINT 'LastActiveAt column already exists in dbo.Users';
END
GO

-- 4. Optional: Add index for AccountStatus if not exists (for Active/Inactive queries)
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = 'IX_Users_AccountStatus' AND object_id = OBJECT_ID('dbo.Users')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_Users_AccountStatus ON dbo.Users (AccountStatus);
    PRINT 'Created index IX_Users_AccountStatus on dbo.Users';
END
ELSE
BEGIN
    PRINT 'Index IX_Users_AccountStatus already exists on dbo.Users';
END
GO

-- 5. Optional: Add index for EnrollmentId if not exists (for student lookup)
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE name = 'IX_Users_EnrollmentId' AND object_id = OBJECT_ID('dbo.Users')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_Users_EnrollmentId ON dbo.Users (EnrollmentId);
    PRINT 'Created index IX_Users_EnrollmentId on dbo.Users';
END
ELSE
BEGIN
    PRINT 'Index IX_Users_EnrollmentId already exists on dbo.Users';
END
GO

PRINT 'Migration 001 completed successfully!';
GO