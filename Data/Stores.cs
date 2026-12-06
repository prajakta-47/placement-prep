using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using PlacementPrep.Helpers;

namespace PlacementPrep.Data
{
    // ===================== USERS =====================
    public class UserStore : SqlRepositoryBase<AppUser>
    {
        protected override string TableName { get { return "AppUsers"; } }
        protected override string KeyColumn { get { return "UserId"; } }
        protected override int GetKey(AppUser e) { return e.UserId; }
        protected override void SetKey(AppUser e, int key) { e.UserId = key; }

        protected override AppUser Map(IDataRecord r)
        {
            return new AppUser
            {
                UserId = Int(r, "UserId"),
                FullName = Str(r, "FullName"),
                Email = Str(r, "Email"),
                PasswordHash = Str(r, "PasswordHash"),
                EnrollmentId = Str(r, "EnrollmentId"),
                UserRole = Str(r, "UserRole"),
                Department = Str(r, "Department"),
                AccountStatus = Str(r, "AccountStatus"),
                IsOnboardingCompleted = Bool(r, "IsOnboardingCompleted"),
                ProfilePictureUrl = Str(r, "ProfilePictureUrl"),
                LastActiveAt = DateN(r, "LastActiveAt"),
                CreatedAt = Date(r, "CreatedAt")
            };
        }

        protected override IEnumerable<KeyValuePair<string, object>> ToColumns(AppUser u)
        {
            yield return new KeyValuePair<string, object>("FullName", u.FullName);
            yield return new KeyValuePair<string, object>("Email", u.Email);
            yield return new KeyValuePair<string, object>("PasswordHash", u.PasswordHash ?? string.Empty);
            yield return new KeyValuePair<string, object>("EnrollmentId", u.EnrollmentId);
            yield return new KeyValuePair<string, object>("UserRole", u.UserRole);
            yield return new KeyValuePair<string, object>("Department", u.Department);
            yield return new KeyValuePair<string, object>("AccountStatus", u.AccountStatus ?? "Active");
            yield return new KeyValuePair<string, object>("IsOnboardingCompleted", u.IsOnboardingCompleted);
            yield return new KeyValuePair<string, object>("ProfilePictureUrl", u.ProfilePictureUrl);
            yield return new KeyValuePair<string, object>("LastActiveAt", u.LastActiveAt);
            yield return new KeyValuePair<string, object>("CreatedAt", u.CreatedAt == default(DateTime) ? DateTime.UtcNow : u.CreatedAt);
        }

        // Polymorphism: the password hash is only ever written by Add / SetPasswordHash, never by Update.
        protected override bool IsUpdatable(string column)
        {
            return base.IsUpdatable(column)
                && !string.Equals(column, "PasswordHash", StringComparison.OrdinalIgnoreCase)
                && !string.Equals(column, "LastActiveAt", StringComparison.OrdinalIgnoreCase);
        }

        public AppUser GetByEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return null;
            return Query("SELECT * FROM dbo.AppUsers WHERE Email = @e",
                c => c.Parameters.AddWithValue("@e", email.Trim())).FirstOrDefault();
        }

        public bool EmailExists(string email)
        {
            return GetByEmail(email) != null;
        }

        public void SetPasswordHash(int userId, string hash)
        {
            Execute("UPDATE dbo.AppUsers SET PasswordHash = @h WHERE UserId = @id", c =>
            {
                c.Parameters.AddWithValue("@h", hash);
                c.Parameters.AddWithValue("@id", userId);
            });
        }

        public void SetStatus(int userId, string status)
        {
            Execute("UPDATE dbo.AppUsers SET AccountStatus = @s WHERE UserId = @id", c =>
            {
                c.Parameters.AddWithValue("@s", status);
                c.Parameters.AddWithValue("@id", userId);
            });
        }

        public void TouchLastActive(int userId)
        {
            Execute("UPDATE dbo.AppUsers SET LastActiveAt = SYSUTCDATETIME() WHERE UserId = @id",
                c => c.Parameters.AddWithValue("@id", userId));
        }
    }

    // ===================== COMPANIES =====================
    public class CompanyStore : SqlRepositoryBase<CompanyItem>
    {
        protected override string TableName { get { return "Companies"; } }
        protected override string KeyColumn { get { return "CompanyId"; } }
        protected override int GetKey(CompanyItem e) { return e.CompanyId; }
        protected override void SetKey(CompanyItem e, int key) { e.CompanyId = key; }

        protected override CompanyItem Map(IDataRecord r)
        {
            return new CompanyItem
            {
                CompanyId = Int(r, "CompanyId"),
                CompanyName = Str(r, "CompanyName"),
                Industry = Str(r, "Industry"),
                WebsiteUrl = Str(r, "WebsiteUrl"),
                RecruiterName = Str(r, "RecruiterName"),
                RecruiterEmail = Str(r, "RecruiterEmail"),
                RecruiterPhone = Str(r, "RecruiterPhone"),
                HiringStatus = Str(r, "HiringStatus"),
                Tier = Str(r, "Tier"),
                ActiveDrivesCount = Int(r, "ActiveDrivesCount"),
                TotalOffersMade = Int(r, "TotalOffersMade"),
                AveragePackageLpa = Dbl(r, "AveragePackageLpa"),
                HighestPackageLpa = Dbl(r, "HighestPackageLpa"),
                About = Str(r, "About"),
                Locations = Str(r, "Locations"),
                AvatarClass = Str(r, "AvatarClass"),
                CreatedAt = Date(r, "CreatedAt"),
                UpdatedAt = Date(r, "UpdatedAt")
            };
        }

        protected override IEnumerable<KeyValuePair<string, object>> ToColumns(CompanyItem c)
        {
            yield return new KeyValuePair<string, object>("CompanyName", c.CompanyName);
            yield return new KeyValuePair<string, object>("Industry", c.Industry);
            yield return new KeyValuePair<string, object>("WebsiteUrl", c.WebsiteUrl);
            yield return new KeyValuePair<string, object>("RecruiterName", c.RecruiterName);
            yield return new KeyValuePair<string, object>("RecruiterEmail", c.RecruiterEmail);
            yield return new KeyValuePair<string, object>("RecruiterPhone", c.RecruiterPhone);
            yield return new KeyValuePair<string, object>("HiringStatus", c.HiringStatus);
            yield return new KeyValuePair<string, object>("Tier", c.Tier);
            yield return new KeyValuePair<string, object>("ActiveDrivesCount", c.ActiveDrivesCount);
            yield return new KeyValuePair<string, object>("TotalOffersMade", c.TotalOffersMade);
            yield return new KeyValuePair<string, object>("AveragePackageLpa", (decimal)c.AveragePackageLpa);
            yield return new KeyValuePair<string, object>("HighestPackageLpa", (decimal)c.HighestPackageLpa);
            yield return new KeyValuePair<string, object>("About", c.About);
            yield return new KeyValuePair<string, object>("Locations", c.Locations);
            yield return new KeyValuePair<string, object>("AvatarClass", c.AvatarClass);
            yield return new KeyValuePair<string, object>("CreatedAt", c.CreatedAt == default(DateTime) ? DateTime.UtcNow : c.CreatedAt);
            yield return new KeyValuePair<string, object>("UpdatedAt", DateTime.UtcNow);
        }
    }

    // ===================== QUESTIONS =====================
    public class QuestionStore : SqlRepositoryBase<QuestionItem>
    {
        protected override string TableName { get { return "Questions"; } }
        protected override string KeyColumn { get { return "QuestionId"; } }
        protected override int GetKey(QuestionItem e) { return e.QuestionId; }
        protected override void SetKey(QuestionItem e, int key) { e.QuestionId = key; }

        protected override QuestionItem Map(IDataRecord r)
        {
            return new QuestionItem
            {
                QuestionId = Int(r, "QuestionId"),
                Code = Str(r, "Code"),
                Category = Str(r, "Category"),
                Topic = Str(r, "Topic"),
                Difficulty = Str(r, "Difficulty"),
                Prompt = Str(r, "Prompt"),
                OptionA = Str(r, "OptionA"),
                OptionB = Str(r, "OptionB"),
                OptionC = Str(r, "OptionC"),
                OptionD = Str(r, "OptionD"),
                CorrectOption = Str(r, "CorrectOption"),
                Explanation = Str(r, "Explanation"),
                UsageCount = Int(r, "UsageCount"),
                ValidationStatus = Str(r, "ValidationStatus"),
                Marks = Int(r, "Marks"),
                NegativeMarks = Dbl(r, "NegativeMarks"),
                CreatedAt = Date(r, "CreatedAt"),
                UpdatedAt = Date(r, "UpdatedAt")
            };
        }

        protected override IEnumerable<KeyValuePair<string, object>> ToColumns(QuestionItem q)
        {
            yield return new KeyValuePair<string, object>("Code", q.Code);
            yield return new KeyValuePair<string, object>("Category", q.Category);
            yield return new KeyValuePair<string, object>("Topic", q.Topic);
            yield return new KeyValuePair<string, object>("Difficulty", q.Difficulty);
            yield return new KeyValuePair<string, object>("Prompt", q.Prompt);
            yield return new KeyValuePair<string, object>("OptionA", q.OptionA);
            yield return new KeyValuePair<string, object>("OptionB", q.OptionB);
            yield return new KeyValuePair<string, object>("OptionC", q.OptionC);
            yield return new KeyValuePair<string, object>("OptionD", q.OptionD);
            yield return new KeyValuePair<string, object>("CorrectOption", q.CorrectOption);
            yield return new KeyValuePair<string, object>("Explanation", q.Explanation);
            yield return new KeyValuePair<string, object>("UsageCount", q.UsageCount);
            yield return new KeyValuePair<string, object>("ValidationStatus", q.ValidationStatus);
            yield return new KeyValuePair<string, object>("Marks", q.Marks);
            yield return new KeyValuePair<string, object>("NegativeMarks", (decimal)q.NegativeMarks);
            yield return new KeyValuePair<string, object>("CreatedAt", q.CreatedAt == default(DateTime) ? DateTime.UtcNow : q.CreatedAt);
            yield return new KeyValuePair<string, object>("UpdatedAt", DateTime.UtcNow);
        }

        /// <summary>Inserts a row whose Code embeds the generated key (QB-APT-0011).</summary>
        public int AddWithCode(QuestionItem q)
        {
            return AddWithGeneratedCode(q, "Code", x => x.Code, (x, c) => x.Code = c, (x, id) =>
            {
                var cat = x.Category ?? "GEN";
                return string.Format(System.Globalization.CultureInfo.InvariantCulture, "QB-{0}-{1:D4}",
                    cat.Substring(0, Math.Min(3, cat.Length)).ToUpperInvariant(), id);
            });
        }
    }

    // ===================== PLACEMENT DRIVES =====================
    public class DriveStore : SqlRepositoryBase<PlacementDriveItem>
    {
        protected override string TableName { get { return "PlacementDrives"; } }
        protected override string KeyColumn { get { return "DriveId"; } }
        protected override int GetKey(PlacementDriveItem e) { return e.DriveId; }
        protected override void SetKey(PlacementDriveItem e, int key) { e.DriveId = key; }

        protected override PlacementDriveItem Map(IDataRecord r)
        {
            return new PlacementDriveItem
            {
                DriveId = Int(r, "DriveId"),
                DriveCode = Str(r, "DriveCode"),
                CompanyId = Int(r, "CompanyId"),
                CompanyName = Str(r, "CompanyName"),
                JobRole = Str(r, "JobRole"),
                JobDescription = Str(r, "JobDescription"),
                DriveDate = Date(r, "DriveDate"),
                ApplicationDeadline = Date(r, "ApplicationDeadline"),
                EligibleDepartments = Str(r, "EligibleDepartments"),
                GraduationBatch = Int(r, "GraduationBatch"),
                MinCgpa = Dbl(r, "MinCgpa"),
                PackageMinLpa = Dbl(r, "PackageMinLpa"),
                PackageMaxLpa = Dbl(r, "PackageMaxLpa"),
                Openings = Int(r, "Openings"),
                DriveStatus = Str(r, "DriveStatus"),
                RecruitmentStages = Str(r, "RecruitmentStages"),
                ApplicantCount = Int(r, "ApplicantCount"),
                ShortlistedCount = Int(r, "ShortlistedCount"),
                OfferedCount = Int(r, "OfferedCount"),
                WorkLocation = Str(r, "WorkLocation"),
                BondDetails = Str(r, "BondDetails"),
                CreatedAt = Date(r, "CreatedAt"),
                UpdatedAt = Date(r, "UpdatedAt")
            };
        }

        protected override IEnumerable<KeyValuePair<string, object>> ToColumns(PlacementDriveItem d)
        {
            yield return new KeyValuePair<string, object>("DriveCode", d.DriveCode);
            yield return new KeyValuePair<string, object>("CompanyId", d.CompanyId);
            yield return new KeyValuePair<string, object>("CompanyName", d.CompanyName);
            yield return new KeyValuePair<string, object>("JobRole", d.JobRole);
            yield return new KeyValuePair<string, object>("JobDescription", d.JobDescription);
            yield return new KeyValuePair<string, object>("DriveDate", d.DriveDate);
            yield return new KeyValuePair<string, object>("ApplicationDeadline", d.ApplicationDeadline);
            yield return new KeyValuePair<string, object>("EligibleDepartments", d.EligibleDepartments);
            yield return new KeyValuePair<string, object>("GraduationBatch", d.GraduationBatch);
            yield return new KeyValuePair<string, object>("MinCgpa", (decimal)d.MinCgpa);
            yield return new KeyValuePair<string, object>("PackageMinLpa", (decimal)d.PackageMinLpa);
            yield return new KeyValuePair<string, object>("PackageMaxLpa", (decimal)d.PackageMaxLpa);
            yield return new KeyValuePair<string, object>("Openings", d.Openings);
            yield return new KeyValuePair<string, object>("DriveStatus", d.DriveStatus);
            yield return new KeyValuePair<string, object>("RecruitmentStages", d.RecruitmentStages);
            yield return new KeyValuePair<string, object>("ApplicantCount", d.ApplicantCount);
            yield return new KeyValuePair<string, object>("ShortlistedCount", d.ShortlistedCount);
            yield return new KeyValuePair<string, object>("OfferedCount", d.OfferedCount);
            yield return new KeyValuePair<string, object>("WorkLocation", d.WorkLocation);
            yield return new KeyValuePair<string, object>("BondDetails", d.BondDetails);
            yield return new KeyValuePair<string, object>("CreatedAt", d.CreatedAt == default(DateTime) ? DateTime.UtcNow : d.CreatedAt);
            yield return new KeyValuePair<string, object>("UpdatedAt", DateTime.UtcNow);
        }

        public int AddWithCode(PlacementDriveItem d)
        {
            return AddWithGeneratedCode(d, "DriveCode", x => x.DriveCode, (x, c) => x.DriveCode = c,
                (x, id) => string.Format(System.Globalization.CultureInfo.InvariantCulture, "DRV-{0}-{1:D3}", DateTime.UtcNow.Year, id));
        }
    }

    // ===================== MOCK TESTS =====================
    public class TestStore : SqlRepositoryBase<TestItem>
    {
        protected override string TableName { get { return "MockTests"; } }
        protected override string KeyColumn { get { return "TestId"; } }
        protected override int GetKey(TestItem e) { return e.TestId; }
        protected override void SetKey(TestItem e, int key) { e.TestId = key; }

        protected override TestItem Map(IDataRecord r)
        {
            var codes = Str(r, "SelectedQuestionCodes");
            return new TestItem
            {
                TestId = Int(r, "TestId"),
                TestCode = Str(r, "TestCode"),
                Title = Str(r, "Title"),
                Company = Str(r, "Company"),
                TestType = Str(r, "TestType"),
                Description = Str(r, "Description"),
                DurationMinutes = Int(r, "DurationMinutes"),
                TotalMarks = Int(r, "TotalMarks"),
                TotalQuestions = Int(r, "TotalQuestions"),
                ScheduledStart = DateN(r, "ScheduledStart"),
                ScheduledEnd = DateN(r, "ScheduledEnd"),
                Status = Str(r, "Status"),
                Instructions = Str(r, "Instructions"),
                CreatedBy = Str(r, "CreatedBy"),
                PassingPercentage = Int(r, "PassingPercentage"),
                TargetDepartment = Str(r, "TargetDepartment"),
                TargetBatch = Str(r, "TargetBatch"),
                ProctoringLevel = Str(r, "ProctoringLevel"),
                NegativeMarking = Bool(r, "NegativeMarking"),
                NegativeMarkValue = Dbl(r, "NegativeMarkValue"),
                ShuffleQuestions = Bool(r, "ShuffleQuestions"),
                SelectedQuestionCodes = string.IsNullOrWhiteSpace(codes)
                    ? new List<string>()
                    : codes.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(c => c.Trim()).ToList(),
                CreatedAt = Date(r, "CreatedAt"),
                UpdatedAt = Date(r, "UpdatedAt")
            };
        }

        protected override IEnumerable<KeyValuePair<string, object>> ToColumns(TestItem t)
        {
            yield return new KeyValuePair<string, object>("TestCode", t.TestCode);
            yield return new KeyValuePair<string, object>("Title", t.Title);
            yield return new KeyValuePair<string, object>("Company", t.Company);
            yield return new KeyValuePair<string, object>("TestType", t.TestType);
            yield return new KeyValuePair<string, object>("Description", t.Description);
            yield return new KeyValuePair<string, object>("DurationMinutes", t.DurationMinutes);
            yield return new KeyValuePair<string, object>("TotalMarks", t.TotalMarks);
            yield return new KeyValuePair<string, object>("TotalQuestions", t.TotalQuestions);
            yield return new KeyValuePair<string, object>("ScheduledStart", t.ScheduledStart);
            yield return new KeyValuePair<string, object>("ScheduledEnd", t.ScheduledEnd);
            yield return new KeyValuePair<string, object>("Status", t.Status);
            yield return new KeyValuePair<string, object>("Instructions", t.Instructions);
            yield return new KeyValuePair<string, object>("CreatedBy", t.CreatedBy);
            yield return new KeyValuePair<string, object>("PassingPercentage", t.PassingPercentage);
            yield return new KeyValuePair<string, object>("TargetDepartment", t.TargetDepartment);
            yield return new KeyValuePair<string, object>("TargetBatch", t.TargetBatch);
            yield return new KeyValuePair<string, object>("ProctoringLevel", t.ProctoringLevel);
            yield return new KeyValuePair<string, object>("NegativeMarking", t.NegativeMarking);
            yield return new KeyValuePair<string, object>("NegativeMarkValue", (decimal)t.NegativeMarkValue);
            yield return new KeyValuePair<string, object>("ShuffleQuestions", t.ShuffleQuestions);
            yield return new KeyValuePair<string, object>("SelectedQuestionCodes",
                t.SelectedQuestionCodes == null ? null : string.Join(",", t.SelectedQuestionCodes));
            yield return new KeyValuePair<string, object>("CreatedAt", t.CreatedAt == default(DateTime) ? DateTime.UtcNow : t.CreatedAt);
            yield return new KeyValuePair<string, object>("UpdatedAt", DateTime.UtcNow);
        }

        public int AddWithCode(TestItem t)
        {
            return AddWithGeneratedCode(t, "TestCode", x => x.TestCode, (x, c) => x.TestCode = c,
                (x, id) => string.Format(System.Globalization.CultureInfo.InvariantCulture, "TST-2026-{0:D3}", id));
        }
    }

    // ===================== CURRICULUM =====================
    public class TrackStore : SqlRepositoryBase<CurriculumTrack>
    {
        protected override string TableName { get { return "CurriculumTracks"; } }
        protected override string KeyColumn { get { return "TrackId"; } }
        protected override bool IsUpdatable(string column) { return true; }
        protected override int GetKey(CurriculumTrack e) { return e.TrackId; }
        protected override void SetKey(CurriculumTrack e, int key) { e.TrackId = key; }

        protected override CurriculumTrack Map(IDataRecord r)
        {
            return new CurriculumTrack
            {
                TrackId = Int(r, "TrackId"),
                Title = Str(r, "Title"),
                Subtitle = Str(r, "Subtitle"),
                DisplayOrder = Int(r, "DisplayOrder")
            };
        }

        protected override IEnumerable<KeyValuePair<string, object>> ToColumns(CurriculumTrack t)
        {
            yield return new KeyValuePair<string, object>("Title", t.Title);
            yield return new KeyValuePair<string, object>("Subtitle", t.Subtitle);
            yield return new KeyValuePair<string, object>("DisplayOrder", t.DisplayOrder);
        }
    }

    public class UnitStore : SqlRepositoryBase<CurriculumUnit>
    {
        protected override string TableName { get { return "CurriculumUnits"; } }
        protected override string KeyColumn { get { return "UnitId"; } }
        protected override bool IsUpdatable(string column) { return true; }
        protected override int GetKey(CurriculumUnit e) { return e.UnitId; }
        protected override void SetKey(CurriculumUnit e, int key) { e.UnitId = key; }

        protected override CurriculumUnit Map(IDataRecord r)
        {
            return new CurriculumUnit
            {
                UnitId = Int(r, "UnitId"),
                TrackId = Int(r, "TrackId"),
                UnitNumber = Int(r, "UnitNumber"),
                Title = Str(r, "Title"),
                CoveragePercent = Int(r, "CoveragePercent")
            };
        }

        protected override IEnumerable<KeyValuePair<string, object>> ToColumns(CurriculumUnit u)
        {
            yield return new KeyValuePair<string, object>("TrackId", u.TrackId);
            yield return new KeyValuePair<string, object>("UnitNumber", u.UnitNumber);
            yield return new KeyValuePair<string, object>("Title", u.Title);
            yield return new KeyValuePair<string, object>("CoveragePercent", u.CoveragePercent);
        }
    }
}
