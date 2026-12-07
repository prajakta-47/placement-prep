using System;
using System.Linq;
using System.Web.UI;
using PlacementPrep.Models;

namespace PlacementPrep.Faculty
{
    public partial class Analytics : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                var students = FacultyDataStore.Students;
                if (students == null || students.Count == 0) return;

                int total = students.Count;
                int strong = students.Count(s => s.ReadinessIndex >= 80m);
                int onTrack = students.Count(s => s.ReadinessIndex >= 65m && s.ReadinessIndex < 80m);
                int needsReview = students.Count(s => s.ReadinessIndex < 65m);

                int pStrong = (int)Math.Round((strong * 100.0) / total);
                int pTrack = (int)Math.Round((onTrack * 100.0) / total);
                int pNeeds = Math.Max(0, 100 - pStrong - pTrack);

                lblStrongFit.Text = string.Format("{0}% ({1} students)", pStrong, strong);
                lblOnTrack.Text = string.Format("{0}% ({1} students)", pTrack, onTrack);
                lblNeedsReview.Text = string.Format("{0}% ({1} students)", pNeeds, needsReview);

                barStrongFit.Style["width"] = pStrong + "%";
                barOnTrack.Style["width"] = pTrack + "%";
                barNeedsReview.Style["width"] = pNeeds + "%";
            }
        }
    }
}
