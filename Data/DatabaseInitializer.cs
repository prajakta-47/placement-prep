using System;
using System.Configuration;
using System.Data.SqlClient;

namespace PlacementPrep.Data
{
    /// <summary>Connection factory for the application database (connection string "PlacementPrepApp").</summary>
    public static class Db
    {
        public const string ConnectionStringName = "PlacementPrepApp";

        public static string ConnectionString
        {
            get
            {
                var cs = ConfigurationManager.ConnectionStrings[ConnectionStringName];
                if (cs != null && !string.IsNullOrWhiteSpace(cs.ConnectionString)) return cs.ConnectionString;
                return @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=PlacementPrepApp;Integrated Security=True;Connect Timeout=15;";
            }
        }

        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }

    /// <summary>
    /// Creates the database and tables on first run (idempotent). If SQL Server is unreachable,
    /// IsAvailable is false and the app keeps working with its in-memory data.
    /// </summary>
    public static class DatabaseInitializer
    {
        private static readonly object Gate = new object();
        private static bool _initialized;
        private static bool _available;

        public static string LastError { get; private set; }

        public static bool IsAvailable
        {
            get
            {
                EnsureInitialized();
                return _available;
            }
        }

        public static void EnsureInitialized()
        {
            if (_initialized) return;
            lock (Gate)
            {
                if (_initialized) return;
                try
                {
                    CreateDatabaseIfMissing();
                    RunSchema();
                    _available = true;
                }
                catch (Exception ex)
                {
                    _available = false;
                    LastError = ex.Message;
                }
                _initialized = true;
            }
        }

        private static void CreateDatabaseIfMissing()
        {
            var builder = new SqlConnectionStringBuilder(Db.ConnectionString);
            var dbName = builder.InitialCatalog;
            builder.InitialCatalog = "master";

            using (var conn = new SqlConnection(builder.ConnectionString))
            using (var cmd = new SqlCommand(
                "IF DB_ID(@name) IS NULL EXEC('CREATE DATABASE [' + @name + ']')", conn))
            {
                cmd.Parameters.AddWithValue("@name", dbName);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private const string SchemaSql = @"
IF OBJECT_ID(N'dbo.AppUsers', N'U') IS NULL
CREATE TABLE dbo.AppUsers
(
    UserId                INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_AppUsers PRIMARY KEY,
    FullName              NVARCHAR(120)  NOT NULL,
    Email                 NVARCHAR(256)  NOT NULL CONSTRAINT UQ_AppUsers_Email UNIQUE,
    PasswordHash          NVARCHAR(500)  NOT NULL,
    EnrollmentId          NVARCHAR(40)   NULL,
    UserRole              NVARCHAR(20)   NOT NULL CONSTRAINT CK_AppUsers_Role CHECK (UserRole IN (N'Admin', N'Faculty', N'Student')),
    Department            NVARCHAR(100)  NULL,
    AccountStatus         NVARCHAR(20)   NOT NULL CONSTRAINT DF_AppUsers_Status DEFAULT (N'Active'),
    IsOnboardingCompleted BIT            NOT NULL CONSTRAINT DF_AppUsers_Onb DEFAULT (0),
    ProfilePictureUrl     NVARCHAR(500)  NULL,
    LastActiveAt          DATETIME2(0)   NULL,
    CreatedAt             DATETIME2(0)   NOT NULL CONSTRAINT DF_AppUsers_Created DEFAULT (SYSUTCDATETIME())
);

IF OBJECT_ID(N'dbo.Companies', N'U') IS NULL
CREATE TABLE dbo.Companies
(
    CompanyId          INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Companies PRIMARY KEY,
    CompanyName        NVARCHAR(150) NOT NULL CONSTRAINT UQ_Companies_Name UNIQUE,
    Industry           NVARCHAR(100) NULL,
    WebsiteUrl         NVARCHAR(250) NULL,
    RecruiterName      NVARCHAR(120) NULL,
    RecruiterEmail     NVARCHAR(256) NULL,
    RecruiterPhone     NVARCHAR(30)  NULL,
    HiringStatus       NVARCHAR(40)  NULL,
    Tier               NVARCHAR(40)  NULL,
    ActiveDrivesCount  INT           NOT NULL CONSTRAINT DF_Companies_Drives DEFAULT (0),
    TotalOffersMade    INT           NOT NULL CONSTRAINT DF_Companies_Offers DEFAULT (0),
    AveragePackageLpa  DECIMAL(9,2)  NOT NULL CONSTRAINT DF_Companies_Avg DEFAULT (0),
    HighestPackageLpa  DECIMAL(9,2)  NOT NULL CONSTRAINT DF_Companies_High DEFAULT (0),
    About              NVARCHAR(MAX) NULL,
    Locations          NVARCHAR(300) NULL,
    AvatarClass        NVARCHAR(60)  NULL,
    CreatedAt          DATETIME2(0)  NOT NULL CONSTRAINT DF_Companies_Created DEFAULT (SYSUTCDATETIME()),
    UpdatedAt          DATETIME2(0)  NOT NULL CONSTRAINT DF_Companies_Updated DEFAULT (SYSUTCDATETIME())
);

IF OBJECT_ID(N'dbo.Questions', N'U') IS NULL
CREATE TABLE dbo.Questions
(
    QuestionId       INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Questions PRIMARY KEY,
    Code             NVARCHAR(40)  NOT NULL CONSTRAINT UQ_Questions_Code UNIQUE,
    Category         NVARCHAR(40)  NOT NULL,
    Topic            NVARCHAR(120) NULL,
    Difficulty       NVARCHAR(15)  NOT NULL,
    Prompt           NVARCHAR(MAX) NOT NULL,
    OptionA          NVARCHAR(1000) NULL,
    OptionB          NVARCHAR(1000) NULL,
    OptionC          NVARCHAR(1000) NULL,
    OptionD          NVARCHAR(1000) NULL,
    CorrectOption    NVARCHAR(10)  NULL,
    Explanation      NVARCHAR(MAX) NULL,
    UsageCount       INT           NOT NULL CONSTRAINT DF_Questions_Usage DEFAULT (0),
    ValidationStatus NVARCHAR(30)  NULL,
    Marks            INT           NOT NULL CONSTRAINT DF_Questions_Marks DEFAULT (1),
    NegativeMarks    DECIMAL(5,2)  NOT NULL CONSTRAINT DF_Questions_Neg DEFAULT (0),
    CreatedAt        DATETIME2(0)  NOT NULL CONSTRAINT DF_Questions_Created DEFAULT (SYSUTCDATETIME()),
    UpdatedAt        DATETIME2(0)  NOT NULL CONSTRAINT DF_Questions_Updated DEFAULT (SYSUTCDATETIME())
);

IF OBJECT_ID(N'dbo.PlacementDrives', N'U') IS NULL
CREATE TABLE dbo.PlacementDrives
(
    DriveId              INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_PlacementDrives PRIMARY KEY,
    DriveCode            NVARCHAR(40)  NOT NULL CONSTRAINT UQ_PlacementDrives_Code UNIQUE,
    CompanyId            INT           NOT NULL CONSTRAINT DF_Drives_Company DEFAULT (0),
    CompanyName          NVARCHAR(150) NOT NULL,
    JobRole              NVARCHAR(150) NOT NULL,
    JobDescription       NVARCHAR(MAX) NULL,
    DriveDate            DATETIME2(0)  NOT NULL,
    ApplicationDeadline  DATETIME2(0)  NOT NULL,
    EligibleDepartments  NVARCHAR(400) NULL,
    GraduationBatch      INT           NOT NULL CONSTRAINT DF_Drives_Batch DEFAULT (0),
    MinCgpa              DECIMAL(4,2)  NOT NULL CONSTRAINT DF_Drives_Cgpa DEFAULT (0),
    PackageMinLpa        DECIMAL(9,2)  NOT NULL CONSTRAINT DF_Drives_PkgMin DEFAULT (0),
    PackageMaxLpa        DECIMAL(9,2)  NOT NULL CONSTRAINT DF_Drives_PkgMax DEFAULT (0),
    Openings             INT           NOT NULL CONSTRAINT DF_Drives_Openings DEFAULT (1),
    DriveStatus          NVARCHAR(20)  NULL,
    RecruitmentStages    NVARCHAR(500) NULL,
    ApplicantCount       INT           NOT NULL CONSTRAINT DF_Drives_Appl DEFAULT (0),
    ShortlistedCount     INT           NOT NULL CONSTRAINT DF_Drives_Short DEFAULT (0),
    OfferedCount         INT           NOT NULL CONSTRAINT DF_Drives_Off DEFAULT (0),
    WorkLocation         NVARCHAR(200) NULL,
    BondDetails          NVARCHAR(300) NULL,
    CreatedAt            DATETIME2(0)  NOT NULL CONSTRAINT DF_Drives_Created DEFAULT (SYSUTCDATETIME()),
    UpdatedAt            DATETIME2(0)  NOT NULL CONSTRAINT DF_Drives_Updated DEFAULT (SYSUTCDATETIME())
);

IF OBJECT_ID(N'dbo.MockTests', N'U') IS NULL
CREATE TABLE dbo.MockTests
(
    TestId                 INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_MockTests PRIMARY KEY,
    TestCode               NVARCHAR(40)  NOT NULL CONSTRAINT UQ_MockTests_Code UNIQUE,
    Title                  NVARCHAR(200) NOT NULL,
    Company                NVARCHAR(150) NULL,
    TestType               NVARCHAR(30)  NULL,
    Description            NVARCHAR(MAX) NULL,
    DurationMinutes        INT           NOT NULL CONSTRAINT DF_Tests_Dur DEFAULT (60),
    TotalMarks             INT           NOT NULL CONSTRAINT DF_Tests_Marks DEFAULT (0),
    TotalQuestions         INT           NOT NULL CONSTRAINT DF_Tests_Qs DEFAULT (0),
    ScheduledStart         DATETIME2(0)  NULL,
    ScheduledEnd           DATETIME2(0)  NULL,
    Status                 NVARCHAR(20)  NULL,
    Instructions           NVARCHAR(MAX) NULL,
    CreatedBy              NVARCHAR(120) NULL,
    PassingPercentage      INT           NOT NULL CONSTRAINT DF_Tests_Pass DEFAULT (65),
    TargetDepartment       NVARCHAR(100) NULL,
    TargetBatch            NVARCHAR(40)  NULL,
    ProctoringLevel        NVARCHAR(100) NULL,
    NegativeMarking        BIT           NOT NULL CONSTRAINT DF_Tests_Neg DEFAULT (0),
    NegativeMarkValue      DECIMAL(5,2)  NOT NULL CONSTRAINT DF_Tests_NegVal DEFAULT (0),
    ShuffleQuestions       BIT           NOT NULL CONSTRAINT DF_Tests_Shuf DEFAULT (0),
    SelectedQuestionCodes  NVARCHAR(MAX) NULL,
    CreatedAt              DATETIME2(0)  NOT NULL CONSTRAINT DF_Tests_Created DEFAULT (SYSUTCDATETIME()),
    UpdatedAt              DATETIME2(0)  NOT NULL CONSTRAINT DF_Tests_Updated DEFAULT (SYSUTCDATETIME())
);

IF OBJECT_ID(N'dbo.CurriculumTracks', N'U') IS NULL
CREATE TABLE dbo.CurriculumTracks
(
    TrackId       INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CurriculumTracks PRIMARY KEY,
    Title         NVARCHAR(200) NOT NULL,
    Subtitle      NVARCHAR(300) NULL,
    DisplayOrder  INT           NOT NULL CONSTRAINT DF_CurTracks_Order DEFAULT (0)
);

IF OBJECT_ID(N'dbo.CurriculumUnits', N'U') IS NULL
CREATE TABLE dbo.CurriculumUnits
(
    UnitId           INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CurriculumUnits PRIMARY KEY,
    TrackId          INT           NOT NULL CONSTRAINT FK_CurUnits_Track REFERENCES dbo.CurriculumTracks(TrackId) ON DELETE CASCADE,
    UnitNumber       INT           NOT NULL,
    Title            NVARCHAR(300) NOT NULL,
    CoveragePercent  INT           NOT NULL CONSTRAINT DF_CurUnits_Cov DEFAULT (0)
        CONSTRAINT CK_CurUnits_Cov CHECK (CoveragePercent BETWEEN 0 AND 100)
);";

        private static void RunSchema()
        {
            using (var conn = Db.CreateConnection())
            using (var cmd = new SqlCommand(SchemaSql, conn))
            {
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
