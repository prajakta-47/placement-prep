using System;
using System.Linq;
using System.Web.UI;
using PlacementPrep.Helpers;

namespace PlacementPrep
{
    public partial class Quantitative : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                int answered = StudentProgressStore.GetAllTestAttempts().Sum(a => a.CorrectCount + a.IncorrectCount);
                int totalDone = Math.Min(50, 32 + answered);
                int pct = (int)Math.Round((totalDone * 100.0) / 50.0);
                lblWeeklyCompleted.Text = totalDone.ToString();
                lblWeeklyPct.Text = pct + "%";
                barWeeklyGoal.Style["width"] = pct + "%";
            }
        }
    }
}
