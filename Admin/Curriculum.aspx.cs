using System;
using System.Globalization;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using PlacementPrep.Helpers;

namespace PlacementPrep
{
    public partial class Curriculum : Page
    {
        private readonly CurriculumRepository _repo = new CurriculumRepository();

        private static readonly string[] Icons =
        {
            "<line x1=\"18\" y1=\"20\" x2=\"18\" y2=\"10\"></line><line x1=\"12\" y1=\"20\" x2=\"12\" y2=\"4\"></line><line x1=\"6\" y1=\"20\" x2=\"6\" y2=\"14\"></line>",
            "<rect x=\"2\" y=\"3\" width=\"20\" height=\"14\" rx=\"2\" ry=\"2\"></rect><line x1=\"8\" y1=\"21\" x2=\"16\" y2=\"21\"></line><line x1=\"12\" y1=\"17\" x2=\"12\" y2=\"21\"></line>",
            "<circle cx=\"12\" cy=\"12\" r=\"3\"></circle><circle cx=\"12\" cy=\"12\" r=\"9\"></circle>",
            "<path d=\"M21 15a2 2 0 0 1-2 2H7l-4 4V5a2 2 0 0 1 2-2h14a2 2 0 0 1 2 2z\"></path>"
        };

        protected string IconPath(int index)
        {
            return Icons[index % Icons.Length];
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) BindPage();
        }

        private void BindPage()
        {
            var tracks = _repo.GetTracks();
            rptTracks.DataSource = tracks;
            rptTracks.DataBind();

            var kpi = _repo.GetKpi();
            litKpiTracks.Text = kpi.Tracks.ToString(CultureInfo.InvariantCulture);
            litKpiUnits.Text = kpi.Units.ToString(CultureInfo.InvariantCulture);
            litKpiFull.Text = kpi.FullyCovered.ToString(CultureInfo.InvariantCulture);
            litKpiCoverage.Text = kpi.AverageCoverage.ToString("0.#", CultureInfo.InvariantCulture) + "%";
            litKpiFaculty.Text = kpi.FacultyMentors.ToString(CultureInfo.InvariantCulture);

            rptFaculty.DataSource = new UserRepository().GetUsersByRole("Faculty")
                .Where(u => string.Equals(u.AccountStatus, "Active", StringComparison.OrdinalIgnoreCase))
                .OrderBy(u => u.FullName).ToList();
            rptFaculty.DataBind();
        }

        // ---------------- track actions ----------------
        protected void btnAddTrack_Click(object sender, EventArgs e)
        {
            ClearMessage();
            hfTrackId.Value = "0";
            litTrackTitle.Text = "Add Track";
            txtTrackTitle.Text = string.Empty;
            txtTrackSubtitle.Text = string.Empty;
            txtTrackOrder.Text = "0";
            pnlTrackModal.Visible = true;
            pnlUnitModal.Visible = false;
        }

        protected void rptTracks_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id)) return;
            ClearMessage();

            switch (e.CommandName)
            {
                case "EditTrack":
                    var track = _repo.GetTrack(id);
                    if (track == null) { ShowMessage("Track not found.", true); return; }
                    hfTrackId.Value = track.TrackId.ToString(CultureInfo.InvariantCulture);
                    litTrackTitle.Text = "Edit Track";
                    txtTrackTitle.Text = track.Title;
                    txtTrackSubtitle.Text = track.Subtitle;
                    txtTrackOrder.Text = track.DisplayOrder.ToString(CultureInfo.InvariantCulture);
                    pnlTrackModal.Visible = true;
                    pnlUnitModal.Visible = false;
                    break;

                case "DeleteTrack":
                    string error;
                    if (_repo.DeleteTrack(id, out error)) { ShowMessage("Track deleted.", false); BindPage(); }
                    else ShowMessage(Server.HtmlEncode(error), true);
                    break;

                case "AddUnit":
                    hfUnitId.Value = "0";
                    hfUnitTrackId.Value = id.ToString(CultureInfo.InvariantCulture);
                    litUnitTitle.Text = "Add Unit";
                    txtUnitTitle.Text = string.Empty;
                    txtUnitNumber.Text = string.Empty;
                    txtCoverage.Text = "0";
                    pnlUnitModal.Visible = true;
                    pnlTrackModal.Visible = false;
                    break;
            }
        }

        protected void rptUnits_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id)) return;
            ClearMessage();

            if (e.CommandName == "EditUnit")
            {
                var unit = _repo.GetUnit(id);
                if (unit == null) { ShowMessage("Unit not found.", true); return; }
                hfUnitId.Value = unit.UnitId.ToString(CultureInfo.InvariantCulture);
                hfUnitTrackId.Value = unit.TrackId.ToString(CultureInfo.InvariantCulture);
                litUnitTitle.Text = "Edit Unit";
                txtUnitTitle.Text = unit.Title;
                txtUnitNumber.Text = unit.UnitNumber.ToString(CultureInfo.InvariantCulture);
                txtCoverage.Text = unit.CoveragePercent.ToString(CultureInfo.InvariantCulture);
                pnlUnitModal.Visible = true;
                pnlTrackModal.Visible = false;
            }
            else if (e.CommandName == "DeleteUnit")
            {
                string error;
                if (_repo.DeleteUnit(id, out error)) { ShowMessage("Unit deleted.", false); BindPage(); }
                else ShowMessage(Server.HtmlEncode(error), true);
            }
        }

        // ---------------- saves ----------------
        protected void btnSaveTrack_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;
            int id, order;
            int.TryParse(hfTrackId.Value, out id);
            int.TryParse(txtTrackOrder.Text, out order);

            var track = new CurriculumTrack { TrackId = id, Title = txtTrackTitle.Text, Subtitle = txtTrackSubtitle.Text, DisplayOrder = order };
            string error;
            if (_repo.SaveTrack(track, out error))
            {
                pnlTrackModal.Visible = false;
                ShowMessage(id == 0 ? "Track created." : "Track updated.", false);
                BindPage();
            }
            else ShowMessage(Server.HtmlEncode(error), true);
        }

        protected void btnSaveUnit_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;
            int id, trackId, number, coverage;
            int.TryParse(hfUnitId.Value, out id);
            int.TryParse(hfUnitTrackId.Value, out trackId);
            int.TryParse(txtUnitNumber.Text, out number);
            int.TryParse(txtCoverage.Text, out coverage);

            var unit = new CurriculumUnit { UnitId = id, TrackId = trackId, UnitNumber = number, Title = txtUnitTitle.Text, CoveragePercent = coverage };
            string error;
            if (_repo.SaveUnit(unit, out error))
            {
                pnlUnitModal.Visible = false;
                ShowMessage(id == 0 ? "Unit added." : "Unit updated.", false);
                BindPage();
            }
            else ShowMessage(Server.HtmlEncode(error), true);
        }

        protected void btnCloseModal_Click(object sender, EventArgs e)
        {
            pnlTrackModal.Visible = false;
            pnlUnitModal.Visible = false;
        }

        private void ShowMessage(string html, bool isError)
        {
            pnlMessage.Visible = true;
            pnlMessage.CssClass = isError ? "users-alert error" : "users-alert success";
            litMessage.Text = html;
        }

        private void ClearMessage()
        {
            pnlMessage.Visible = false;
            litMessage.Text = string.Empty;
        }
    }
}
