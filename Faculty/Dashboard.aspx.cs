using System;
using System.Linq;
using System.Web.UI;
using PlacementPrep.Models;

namespace PlacementPrep
{
    public partial class FacultyDashboard : Page
    {
        private readonly StudentRepositoryDb _studentRepo = new StudentRepositoryDb();
        private readonly PlacementDriveRepositoryDb _driveRepo = new PlacementDriveRepositoryDb();
        private readonly ApplicationRepositoryDb _applicationRepo = new ApplicationRepositoryDb();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                var students = FacultyDataStore.Students;
                if (students != null && students.Count > 0)
                {
                    int avgScore = (int)Math.Round(students.Average(s => s.AvgScore));
                    int avgReadiness = (int)Math.Round(students.Average(s => s.ReadinessIndex));
                    int readyCount = students.Count(s => s.ReadinessIndex >= 75m);
                    int pct = (int)Math.Round((readyCount * 100.0) / students.Count);

                    lblAptitudeAvg.Text = avgScore + "%";
                    lblReadinessAvg.Text = avgReadiness + "%";
                    lblReadyCount.Text = readyCount.ToString();
                    lblTotalCohort.Text = students.Count.ToString();
                    barReadyFill.Style["width"] = pct + "%";
                }

                rptRecentLogs.DataSource = FacultyDataStore.Logs.Take(4).ToList();
                rptRecentLogs.DataBind();

                rptUpcomingDrives.DataSource = FacultyDataStore.Drives.Take(3).ToList();
                rptUpcomingDrives.DataBind();
            }
        }
    }
}
