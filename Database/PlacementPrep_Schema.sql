/*
    Placement Preparation Portal - Minimal SQL Server Database
    Total: 20 tables
    Target: SQL Server / ASP.NET Web Forms (.NET Framework 4.7.2)

    Notes:
    - This is a fresh-schema script. Run it in a new database.
    - It does not drop or overwrite existing tables.
    - PasswordHash must contain a securely generated password hash, never a plain-text password.
    - Resume files are stored on disk; Resume.FilePath stores the relative/absolute path.
*/

IF DB_ID(N'PlacementPrepDB') IS NULL
BEGIN
    CREATE DATABASE PlacementPrepDB;
END
GO

USE PlacementPrepDB;
GO

/* 1. Users */
CREATE TABLE dbo.Users
(
    UserId          INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
    FullName        NVARCHAR(120) NOT NULL,
    Email           NVARCHAR(256) NOT NULL,
    PasswordHash    NVARCHAR(500) NOT NULL,
    Role            NVARCHAR(20) NOT NULL,
    IsActive        BIT NOT NULL CONSTRAINT DF_Users_IsActive DEFAULT (1),
    CreatedAt       DATETIME2(0) NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT (SYSDATETIME()),
    CONSTRAINT UQ_Users_Email UNIQUE (Email),
    CONSTRAINT CK_Users_Role CHECK (Role IN (N'Admin', N'Faculty', N'Student'))
);
GO

/* 2. Departments */
CREATE TABLE dbo.Departments
(
    DepartmentId    INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Departments PRIMARY KEY,
    DepartmentName  NVARCHAR(100) NOT NULL,
    DepartmentCode  NVARCHAR(20) NOT NULL,
    IsActive        BIT NOT NULL CONSTRAINT DF_Departments_IsActive DEFAULT (1),
    CONSTRAINT UQ_Departments_Name UNIQUE (DepartmentName),
    CONSTRAINT UQ_Departments_Code UNIQUE (DepartmentCode)
);
GO

/* 3. Cohorts: program, batch and academic year are kept together */
CREATE TABLE dbo.Cohorts
(
    CohortId        INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Cohorts PRIMARY KEY,
    DepartmentId    INT NOT NULL,
    CohortName      NVARCHAR(100) NOT NULL,
    ProgramName     NVARCHAR(100) NOT NULL,
    BatchName       NVARCHAR(30) NOT NULL,
    AcademicYear    NVARCHAR(20) NOT NULL,
    StartYear       SMALLINT NULL,
    EndYear         SMALLINT NULL,
    CONSTRAINT FK_Cohorts_Departments
        FOREIGN KEY (DepartmentId) REFERENCES dbo.Departments(DepartmentId),
    CONSTRAINT UQ_Cohorts_Name UNIQUE (CohortName),
    CONSTRAINT CK_Cohorts_Years CHECK (EndYear IS NULL OR StartYear IS NULL OR EndYear >= StartYear)
);
GO

/* 4. StudentProfiles: one profile per student user */
CREATE TABLE dbo.StudentProfiles
(
    UserId          INT NOT NULL CONSTRAINT PK_StudentProfiles PRIMARY KEY,
    EnrollmentNo    NVARCHAR(30) NOT NULL,
    CohortId        INT NOT NULL,
    PhoneNumber     NVARCHAR(20) NULL,
    CGPA            DECIMAL(4,2) NULL,
    BacklogCount    INT NOT NULL CONSTRAINT DF_StudentProfiles_Backlogs DEFAULT (0),
    CONSTRAINT FK_StudentProfiles_Users
        FOREIGN KEY (UserId) REFERENCES dbo.Users(UserId),
    CONSTRAINT FK_StudentProfiles_Cohorts
        FOREIGN KEY (CohortId) REFERENCES dbo.Cohorts(CohortId),
    CONSTRAINT UQ_StudentProfiles_EnrollmentNo UNIQUE (EnrollmentNo),
    CONSTRAINT CK_StudentProfiles_CGPA CHECK (CGPA IS NULL OR (CGPA >= 0 AND CGPA <= 10)),
    CONSTRAINT CK_StudentProfiles_Backlogs CHECK (BacklogCount >= 0)
);
GO

/* 5. FacultyProfiles: one profile per faculty user */
CREATE TABLE dbo.FacultyProfiles
(
    UserId          INT NOT NULL CONSTRAINT PK_FacultyProfiles PRIMARY KEY,
    EmployeeCode    NVARCHAR(30) NOT NULL,
    DepartmentId    INT NOT NULL,
    Designation     NVARCHAR(80) NULL,
    PhoneNumber     NVARCHAR(20) NULL,
    CONSTRAINT FK_FacultyProfiles_Users
        FOREIGN KEY (UserId) REFERENCES dbo.Users(UserId),
    CONSTRAINT FK_FacultyProfiles_Departments
        FOREIGN KEY (DepartmentId) REFERENCES dbo.Departments(DepartmentId),
    CONSTRAINT UQ_FacultyProfiles_EmployeeCode UNIQUE (EmployeeCode)
);
GO

/* 6. Companies */
CREATE TABLE dbo.Companies
(
    CompanyId       INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Companies PRIMARY KEY,
    CompanyName     NVARCHAR(150) NOT NULL,
    Industry        NVARCHAR(100) NULL,
    Website         NVARCHAR(250) NULL,
    Location        NVARCHAR(150) NULL,
    ContactName     NVARCHAR(120) NULL,
    ContactEmail    NVARCHAR(256) NULL,
    ContactPhone    NVARCHAR(20) NULL,
    CreatedAt       DATETIME2(0) NOT NULL CONSTRAINT DF_Companies_CreatedAt DEFAULT (SYSDATETIME())
);
GO

/* 7. PlacementDrives */
CREATE TABLE dbo.PlacementDrives
(
    DriveId             INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_PlacementDrives PRIMARY KEY,
    CompanyId           INT NOT NULL,
    DriveTitle          NVARCHAR(150) NOT NULL,
    JobRole             NVARCHAR(120) NULL,
    JobDescription      NVARCHAR(MAX) NULL,
    PackageLPA          DECIMAL(8,2) NULL,
    MinimumCGPA         DECIMAL(4,2) NULL,
    MaximumBacklogs     INT NOT NULL CONSTRAINT DF_PlacementDrives_MaxBacklogs DEFAULT (0),
    ApplicationDeadline DATETIME2(0) NULL,
    DriveDate           DATETIME2(0) NULL,
    DriveStatus         NVARCHAR(20) NOT NULL CONSTRAINT DF_PlacementDrives_Status DEFAULT (N'Upcoming'),
    CreatedBy           INT NULL,
    CreatedAt           DATETIME2(0) NOT NULL CONSTRAINT DF_PlacementDrives_CreatedAt DEFAULT (SYSDATETIME()),
    CONSTRAINT FK_PlacementDrives_Companies
        FOREIGN KEY (CompanyId) REFERENCES dbo.Companies(CompanyId),
    CONSTRAINT FK_PlacementDrives_Users
        FOREIGN KEY (CreatedBy) REFERENCES dbo.Users(UserId),
    CONSTRAINT CK_PlacementDrives_Package CHECK (PackageLPA IS NULL OR PackageLPA >= 0),
    CONSTRAINT CK_PlacementDrives_MinCGPA CHECK (MinimumCGPA IS NULL OR (MinimumCGPA >= 0 AND MinimumCGPA <= 10)),
    CONSTRAINT CK_PlacementDrives_MaxBacklogs CHECK (MaximumBacklogs >= 0),
    CONSTRAINT CK_PlacementDrives_Status CHECK (DriveStatus IN (N'Upcoming', N'Open', N'Closed', N'Completed', N'Cancelled'))
);
GO

/* 8. DriveApplications */
CREATE TABLE dbo.DriveApplications
(
    ApplicationId   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_DriveApplications PRIMARY KEY,
    DriveId         INT NOT NULL,
    StudentId       INT NOT NULL,
    AppliedAt       DATETIME2(0) NOT NULL CONSTRAINT DF_DriveApplications_AppliedAt DEFAULT (SYSDATETIME()),
    ApplicationStatus NVARCHAR(20) NOT NULL CONSTRAINT DF_DriveApplications_Status DEFAULT (N'Applied'),
    Remarks         NVARCHAR(500) NULL,
    CONSTRAINT FK_DriveApplications_Drives
        FOREIGN KEY (DriveId) REFERENCES dbo.PlacementDrives(DriveId),
    CONSTRAINT FK_DriveApplications_Students
        FOREIGN KEY (StudentId) REFERENCES dbo.StudentProfiles(UserId),
    CONSTRAINT UQ_DriveApplications_Drive_Student UNIQUE (DriveId, StudentId),
    CONSTRAINT CK_DriveApplications_Status CHECK
        (ApplicationStatus IN (N'Applied', N'Shortlisted', N'Rejected', N'Selected', N'Withdrawn'))
);
GO

/* 9. QuestionCategories */
CREATE TABLE dbo.QuestionCategories
(
    CategoryId      INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_QuestionCategories PRIMARY KEY,
    CategoryName    NVARCHAR(100) NOT NULL,
    Description     NVARCHAR(300) NULL,
    CONSTRAINT UQ_QuestionCategories_Name UNIQUE (CategoryName)
);
GO

/* 10. Questions: MCQ question bank */
CREATE TABLE dbo.Questions
(
    QuestionId      INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Questions PRIMARY KEY,
    CategoryId      INT NOT NULL,
    QuestionText    NVARCHAR(MAX) NOT NULL,
    Difficulty      NVARCHAR(15) NOT NULL CONSTRAINT DF_Questions_Difficulty DEFAULT (N'Medium'),
    Explanation     NVARCHAR(MAX) NULL,
    CreatedBy       INT NULL,
    CreatedAt       DATETIME2(0) NOT NULL CONSTRAINT DF_Questions_CreatedAt DEFAULT (SYSDATETIME()),
    IsActive        BIT NOT NULL CONSTRAINT DF_Questions_IsActive DEFAULT (1),
    CONSTRAINT FK_Questions_Categories
        FOREIGN KEY (CategoryId) REFERENCES dbo.QuestionCategories(CategoryId),
    CONSTRAINT FK_Questions_Users
        FOREIGN KEY (CreatedBy) REFERENCES dbo.Users(UserId),
    CONSTRAINT CK_Questions_Difficulty CHECK (Difficulty IN (N'Easy', N'Medium', N'Hard'))
);
GO

/* 11. QuestionOptions */
CREATE TABLE dbo.QuestionOptions
(
    OptionId        INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_QuestionOptions PRIMARY KEY,
    QuestionId      INT NOT NULL,
    OptionText      NVARCHAR(1000) NOT NULL,
    IsCorrect       BIT NOT NULL CONSTRAINT DF_QuestionOptions_IsCorrect DEFAULT (0),
    DisplayOrder    TINYINT NOT NULL,
    CONSTRAINT FK_QuestionOptions_Questions
        FOREIGN KEY (QuestionId) REFERENCES dbo.Questions(QuestionId),
    CONSTRAINT UQ_QuestionOptions_Question_Order UNIQUE (QuestionId, DisplayOrder),
    CONSTRAINT UQ_QuestionOptions_Option_Question UNIQUE (OptionId, QuestionId)
);
GO

/* 12. Assessments */
CREATE TABLE dbo.Assessments
(
    AssessmentId    INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Assessments PRIMARY KEY,
    Title           NVARCHAR(150) NOT NULL,
    Description     NVARCHAR(500) NULL,
    DurationMinutes INT NOT NULL,
    StartDate       DATETIME2(0) NULL,
    EndDate         DATETIME2(0) NULL,
    AssessmentStatus NVARCHAR(20) NOT NULL CONSTRAINT DF_Assessments_Status DEFAULT (N'Draft'),
    CreatedBy       INT NOT NULL,
    CreatedAt       DATETIME2(0) NOT NULL CONSTRAINT DF_Assessments_CreatedAt DEFAULT (SYSDATETIME()),
    CONSTRAINT FK_Assessments_Users
        FOREIGN KEY (CreatedBy) REFERENCES dbo.Users(UserId),
    CONSTRAINT CK_Assessments_Duration CHECK (DurationMinutes > 0),
    CONSTRAINT CK_Assessments_Dates CHECK (EndDate IS NULL OR StartDate IS NULL OR EndDate >= StartDate),
    CONSTRAINT CK_Assessments_Status CHECK (AssessmentStatus IN (N'Draft', N'Published', N'Closed'))
);
GO

/* 13. AssessmentSections */
CREATE TABLE dbo.AssessmentSections
(
    SectionId       INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_AssessmentSections PRIMARY KEY,
    AssessmentId    INT NOT NULL,
    SectionName     NVARCHAR(100) NOT NULL,
    DisplayOrder    SMALLINT NOT NULL,
    CONSTRAINT FK_AssessmentSections_Assessments
        FOREIGN KEY (AssessmentId) REFERENCES dbo.Assessments(AssessmentId),
    CONSTRAINT UQ_AssessmentSections_Order UNIQUE (AssessmentId, DisplayOrder)
);
GO

/* 14. AssessmentQuestions: questions and marks within a section */
CREATE TABLE dbo.AssessmentQuestions
(
    AssessmentQuestionId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_AssessmentQuestions PRIMARY KEY,
    SectionId       INT NOT NULL,
    QuestionId      INT NOT NULL,
    Marks           DECIMAL(6,2) NOT NULL CONSTRAINT DF_AssessmentQuestions_Marks DEFAULT (1),
    NegativeMarks   DECIMAL(6,2) NOT NULL CONSTRAINT DF_AssessmentQuestions_NegativeMarks DEFAULT (0),
    DisplayOrder    SMALLINT NOT NULL,
    CONSTRAINT FK_AssessmentQuestions_Sections
        FOREIGN KEY (SectionId) REFERENCES dbo.AssessmentSections(SectionId),
    CONSTRAINT FK_AssessmentQuestions_Questions
        FOREIGN KEY (QuestionId) REFERENCES dbo.Questions(QuestionId),
    CONSTRAINT UQ_AssessmentQuestions_Section_Question UNIQUE (SectionId, QuestionId),
    CONSTRAINT UQ_AssessmentQuestions_Section_Order UNIQUE (SectionId, DisplayOrder),
    CONSTRAINT CK_AssessmentQuestions_Marks CHECK (Marks >= 0 AND NegativeMarks >= 0)
);
GO

/* 15. AssessmentAttempts */
CREATE TABLE dbo.AssessmentAttempts
(
    AttemptId       INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_AssessmentAttempts PRIMARY KEY,
    AssessmentId    INT NOT NULL,
    StudentId       INT NOT NULL,
    StartedAt       DATETIME2(0) NOT NULL CONSTRAINT DF_AssessmentAttempts_StartedAt DEFAULT (SYSDATETIME()),
    SubmittedAt     DATETIME2(0) NULL,
    Score           DECIMAL(8,2) NULL,
    AttemptStatus   NVARCHAR(20) NOT NULL CONSTRAINT DF_AssessmentAttempts_Status DEFAULT (N'InProgress'),
    CONSTRAINT FK_AssessmentAttempts_Assessments
        FOREIGN KEY (AssessmentId) REFERENCES dbo.Assessments(AssessmentId),
    CONSTRAINT FK_AssessmentAttempts_Students
        FOREIGN KEY (StudentId) REFERENCES dbo.StudentProfiles(UserId),
    CONSTRAINT CK_AssessmentAttempts_Status CHECK (AttemptStatus IN (N'InProgress', N'Submitted', N'Evaluated')),
    CONSTRAINT CK_AssessmentAttempts_Score CHECK (Score IS NULL OR Score >= 0)
);
GO

/* 16. AttemptAnswers */
CREATE TABLE dbo.AttemptAnswers
(
    AttemptAnswerId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_AttemptAnswers PRIMARY KEY,
    AttemptId       INT NOT NULL,
    QuestionId      INT NOT NULL,
    SelectedOptionId INT NULL,
    AnswerText      NVARCHAR(MAX) NULL,
    IsCorrect       BIT NULL,
    MarksAwarded    DECIMAL(6,2) NULL,
    AnsweredAt      DATETIME2(0) NOT NULL CONSTRAINT DF_AttemptAnswers_AnsweredAt DEFAULT (SYSDATETIME()),
    CONSTRAINT FK_AttemptAnswers_Attempts
        FOREIGN KEY (AttemptId) REFERENCES dbo.AssessmentAttempts(AttemptId),
    CONSTRAINT FK_AttemptAnswers_Questions
        FOREIGN KEY (QuestionId) REFERENCES dbo.Questions(QuestionId),
    CONSTRAINT FK_AttemptAnswers_SelectedOption
        FOREIGN KEY (SelectedOptionId, QuestionId)
        REFERENCES dbo.QuestionOptions(OptionId, QuestionId),
    CONSTRAINT UQ_AttemptAnswers_Attempt_Question UNIQUE (AttemptId, QuestionId)
);
GO

/* 17. CodingProblems */
CREATE TABLE dbo.CodingProblems
(
    ProblemId       INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CodingProblems PRIMARY KEY,
    Title           NVARCHAR(150) NOT NULL,
    ProblemStatement NVARCHAR(MAX) NOT NULL,
    Difficulty      NVARCHAR(15) NOT NULL CONSTRAINT DF_CodingProblems_Difficulty DEFAULT (N'Medium'),
    InputFormat     NVARCHAR(MAX) NULL,
    OutputFormat    NVARCHAR(MAX) NULL,
    ConstraintsText NVARCHAR(MAX) NULL,
    SampleInput     NVARCHAR(MAX) NULL,
    SampleOutput    NVARCHAR(MAX) NULL,
    CreatedBy       INT NULL,
    CreatedAt       DATETIME2(0) NOT NULL CONSTRAINT DF_CodingProblems_CreatedAt DEFAULT (SYSDATETIME()),
    IsActive        BIT NOT NULL CONSTRAINT DF_CodingProblems_IsActive DEFAULT (1),
    CONSTRAINT FK_CodingProblems_Users
        FOREIGN KEY (CreatedBy) REFERENCES dbo.Users(UserId),
    CONSTRAINT CK_CodingProblems_Difficulty CHECK (Difficulty IN (N'Easy', N'Medium', N'Hard'))
);
GO

/* 18. CodingSubmissions */
CREATE TABLE dbo.CodingSubmissions
(
    SubmissionId    INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CodingSubmissions PRIMARY KEY,
    ProblemId       INT NOT NULL,
    StudentId       INT NOT NULL,
    ProgrammingLanguage NVARCHAR(40) NOT NULL,
    SourceCode      NVARCHAR(MAX) NOT NULL,
    SubmissionStatus NVARCHAR(20) NOT NULL CONSTRAINT DF_CodingSubmissions_Status DEFAULT (N'Pending'),
    Score           DECIMAL(6,2) NULL,
    SubmittedAt     DATETIME2(0) NOT NULL CONSTRAINT DF_CodingSubmissions_SubmittedAt DEFAULT (SYSDATETIME()),
    CONSTRAINT FK_CodingSubmissions_Problems
        FOREIGN KEY (ProblemId) REFERENCES dbo.CodingProblems(ProblemId),
    CONSTRAINT FK_CodingSubmissions_Students
        FOREIGN KEY (StudentId) REFERENCES dbo.StudentProfiles(UserId),
    CONSTRAINT CK_CodingSubmissions_Status CHECK
        (SubmissionStatus IN (N'Pending', N'Accepted', N'WrongAnswer', N'CompilationError', N'RuntimeError', N'Failed')),
    CONSTRAINT CK_CodingSubmissions_Score CHECK (Score IS NULL OR (Score >= 0 AND Score <= 100))
);
GO

/* 19. Resumes: store file metadata and path, not the file bytes */
CREATE TABLE dbo.Resumes
(
    ResumeId        INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Resumes PRIMARY KEY,
    StudentId       INT NOT NULL,
    FileName        NVARCHAR(255) NOT NULL,
    FilePath        NVARCHAR(500) NOT NULL,
    FileType        NVARCHAR(50) NULL,
    FileSizeBytes   BIGINT NULL,
    IsPrimary       BIT NOT NULL CONSTRAINT DF_Resumes_IsPrimary DEFAULT (0),
    UploadedAt      DATETIME2(0) NOT NULL CONSTRAINT DF_Resumes_UploadedAt DEFAULT (SYSDATETIME()),
    CONSTRAINT FK_Resumes_Students
        FOREIGN KEY (StudentId) REFERENCES dbo.StudentProfiles(UserId),
    CONSTRAINT CK_Resumes_FileSize CHECK (FileSizeBytes IS NULL OR FileSizeBytes >= 0)
);
GO

/* Only one primary resume per student */
CREATE UNIQUE INDEX UX_Resumes_OnePrimaryPerStudent
ON dbo.Resumes(StudentId)
WHERE IsPrimary = 1;
GO

/* 20. Notifications: one notification addressed to one user */
CREATE TABLE dbo.Notifications
(
    NotificationId  INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Notifications PRIMARY KEY,
    UserId          INT NOT NULL,
    Title           NVARCHAR(150) NOT NULL,
    Message         NVARCHAR(1000) NOT NULL,
    IsRead          BIT NOT NULL CONSTRAINT DF_Notifications_IsRead DEFAULT (0),
    CreatedAt       DATETIME2(0) NOT NULL CONSTRAINT DF_Notifications_CreatedAt DEFAULT (SYSDATETIME()),
    CONSTRAINT FK_Notifications_Users
        FOREIGN KEY (UserId) REFERENCES dbo.Users(UserId)
);
GO

/* Helpful indexes for common list/filter pages */
CREATE INDEX IX_StudentProfiles_CohortId ON dbo.StudentProfiles(CohortId);
CREATE INDEX IX_FacultyProfiles_DepartmentId ON dbo.FacultyProfiles(DepartmentId);
CREATE INDEX IX_PlacementDrives_CompanyId ON dbo.PlacementDrives(CompanyId);
CREATE INDEX IX_PlacementDrives_DriveStatus ON dbo.PlacementDrives(DriveStatus);
CREATE INDEX IX_DriveApplications_StudentId ON dbo.DriveApplications(StudentId);
CREATE INDEX IX_Questions_CategoryId ON dbo.Questions(CategoryId);
CREATE INDEX IX_AssessmentQuestions_QuestionId ON dbo.AssessmentQuestions(QuestionId);
CREATE INDEX IX_AssessmentAttempts_StudentId ON dbo.AssessmentAttempts(StudentId);
CREATE INDEX IX_CodingSubmissions_StudentId ON dbo.CodingSubmissions(StudentId);
CREATE INDEX IX_Notifications_UserId_IsRead ON dbo.Notifications(UserId, IsRead);
GO

PRINT 'PlacementPrepDB minimal schema created successfully (20 tables).';
GO
