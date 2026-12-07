using System.Collections.Generic;

namespace PlacementPrep.Helpers
{
    /// <summary>A preparation track (e.g. "Data Structures &amp; Algorithmic Mastery") made of units.</summary>
    public class CurriculumTrack
    {
        public int TrackId { get; set; }
        public string Title { get; set; }
        public string Subtitle { get; set; }
        public int DisplayOrder { get; set; }
        public List<CurriculumUnit> Units { get; set; }

        public CurriculumTrack()
        {
            Units = new List<CurriculumUnit>();
        }

        public double AverageCoverage
        {
            get
            {
                if (Units == null || Units.Count == 0) return 0;
                double sum = 0;
                foreach (var u in Units) sum += u.CoveragePercent;
                return sum / Units.Count;
            }
        }
    }

    /// <summary>One milestone inside a track, with how much of it has been covered (0-100).</summary>
    public class CurriculumUnit
    {
        public int UnitId { get; set; }
        public int TrackId { get; set; }
        public int UnitNumber { get; set; }
        public string Title { get; set; }
        public int CoveragePercent { get; set; }

        public string CoverageClass
        {
            get
            {
                if (CoveragePercent >= 90) return "status-pill status-active";
                if (CoveragePercent >= 50) return "status-pill status-process";
                return "status-pill status-draft";
            }
        }
    }

    public class CurriculumKpi
    {
        public int Tracks { get; set; }
        public int Units { get; set; }
        public double AverageCoverage { get; set; }
        public int FullyCovered { get; set; }
        public int FacultyMentors { get; set; }
    }
}
