using System;

namespace PlacementPrep.Helpers
{
    /// <summary>Capability interface: anything that can describe itself for the audit trail.</summary>
    public interface IAuditable
    {
        string AuditLabel { get; }
    }

    /// <summary>
    /// Abstract base class for a signed-in account. Each role is a subclass that overrides the
    /// abstract/virtual members (polymorphism), so calling code never needs a role switch.
    /// </summary>
    public abstract class UserAccount : IAuditable
    {
        protected UserAccount(AppUser user)
        {
            if (user == null) throw new ArgumentNullException(nameof(user));
            User = user;
        }

        public AppUser User { get; private set; }

        public abstract string Role { get; }
        public abstract string DashboardUrl { get; }

        public virtual string DisplayName
        {
            get { return string.IsNullOrWhiteSpace(User.FullName) ? User.Email : User.FullName; }
        }

        public virtual string WelcomeMessage
        {
            get { return "Welcome back, " + DisplayName + "."; }
        }

        public string AuditLabel
        {
            get { return Role + ":" + User.Email; }
        }

        /// <summary>Factory: picks the right subclass from the stored role.</summary>
        public static UserAccount Create(AppUser user)
        {
            if (user == null) throw new ArgumentNullException(nameof(user));
            switch ((user.UserRole ?? string.Empty).Trim().ToLowerInvariant())
            {
                case "admin": return new AdminAccount(user);
                case "faculty": return new FacultyAccount(user);
                default: return new StudentAccount(user);
            }
        }
    }

    public sealed class StudentAccount : UserAccount
    {
        public StudentAccount(AppUser user) : base(user) { }
        public override string Role { get { return "Student"; } }
        public override string DashboardUrl { get { return "~/Student/Dashboard.aspx"; } }
        public override string WelcomeMessage { get { return "Ready to practice, " + DisplayName + "?"; } }
    }

    public sealed class FacultyAccount : UserAccount
    {
        public FacultyAccount(AppUser user) : base(user) { }
        public override string Role { get { return "Faculty"; } }
        public override string DashboardUrl { get { return "~/Faculty/Dashboard.aspx"; } }
        public override string DisplayName { get { return "Prof. " + base.DisplayName.Replace("Prof. ", string.Empty); } }
    }

    public sealed class AdminAccount : UserAccount
    {
        public AdminAccount(AppUser user) : base(user) { }
        public override string Role { get { return "Admin"; } }
        public override string DashboardUrl { get { return "~/Admin/AdminDashboard.aspx"; } }
    }
}
