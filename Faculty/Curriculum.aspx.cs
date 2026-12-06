using System;
using System.Web.UI;
using PlacementPrep.Helpers;

namespace PlacementPrep.Faculty
{
    public partial class Curriculum : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                rptSubjects.DataSource = new CurriculumRepository().GetTracks();
                rptSubjects.DataBind();
            }
        }
    }
}
