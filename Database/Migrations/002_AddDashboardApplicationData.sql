-- Dashboard data required by the existing ADO.NET repositories.
-- Run against the PlacementPrepDB database after the base schema.
USE PlacementPrepDB;
GO

IF COL_LENGTH('dbo.PlacementDrives', 'ApplicationDeadline') IS NULL
    ALTER TABLE dbo.PlacementDrives ADD ApplicationDeadline DATETIME NULL;
GO
UPDATE dbo.PlacementDrives
SET ApplicationDeadline = DATEADD(day, -7, COALESCE(TRY_CONVERT(DATETIME, EventDate, 106), GETDATE()))
WHERE ApplicationDeadline IS NULL;
GO
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.PlacementDrives') AND name='ApplicationDeadline' AND is_nullable=1)
    ALTER TABLE dbo.PlacementDrives ALTER COLUMN ApplicationDeadline DATETIME NOT NULL;
GO
IF NOT EXISTS (SELECT 1 FROM sys.default_constraints WHERE parent_object_id=OBJECT_ID('dbo.PlacementDrives') AND name='DF_PlacementDrives_ApplicationDeadline')
    ALTER TABLE dbo.PlacementDrives ADD CONSTRAINT DF_PlacementDrives_ApplicationDeadline DEFAULT GETDATE() FOR ApplicationDeadline;
GO
IF COL_LENGTH('dbo.PlacementDrives', 'Openings') IS NULL
    ALTER TABLE dbo.PlacementDrives ADD Openings INT NOT NULL
        CONSTRAINT DF_PlacementDrives_Openings DEFAULT 10;
GO
IF COL_LENGTH('dbo.PlacementDrives', 'GraduationBatch') IS NULL
    ALTER TABLE dbo.PlacementDrives ADD GraduationBatch INT NOT NULL
        CONSTRAINT DF_PlacementDrives_GraduationBatch DEFAULT (DATEPART(year, GETDATE()));
GO
IF COL_LENGTH('dbo.PlacementDrives', 'EligibleDepartments') IS NULL
    ALTER TABLE dbo.PlacementDrives ADD EligibleDepartments NVARCHAR(500) NULL;
GO

IF OBJECT_ID(N'dbo.Applications', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Applications (
        ApplicationId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Applications PRIMARY KEY,
        StudentRollNo NVARCHAR(50) NOT NULL,
        DriveId NVARCHAR(50) NOT NULL,
        ApplicationDate DATETIME NOT NULL CONSTRAINT DF_Applications_ApplicationDate DEFAULT GETDATE(),
        Status NVARCHAR(30) NOT NULL CONSTRAINT DF_Applications_Status DEFAULT 'Applied',
        RecruitmentStage NVARCHAR(100) NULL,
        OfferPackageLpa DECIMAL(6,2) NULL,
        ResumeVersion NVARCHAR(100) NULL,
        UpdatedAt DATETIME NOT NULL CONSTRAINT DF_Applications_UpdatedAt DEFAULT GETDATE(),
        CONSTRAINT FK_Applications_Students FOREIGN KEY (StudentRollNo) REFERENCES dbo.Students(RollNo),
        CONSTRAINT FK_Applications_Drives FOREIGN KEY (DriveId) REFERENCES dbo.PlacementDrives(DriveId),
        CONSTRAINT UQ_Applications_Student_Drive UNIQUE (StudentRollNo, DriveId),
        CONSTRAINT CK_Applications_Status CHECK (Status IN ('Applied','Shortlisted','In Process','Offered','Rejected','Withdrawn'))
    );
    CREATE INDEX IX_Applications_Student_Date ON dbo.Applications (StudentRollNo, ApplicationDate DESC);
    CREATE INDEX IX_Applications_Drive_Status ON dbo.Applications (DriveId, Status);
END
GO
