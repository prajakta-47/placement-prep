using System;
using System.Collections.Generic;
using System.Linq;
using PlacementPrep.Data;

namespace PlacementPrep.Helpers
{
    /// <summary>
    /// Curriculum tracks and their units, stored in SQL Server (CurriculumTracks / CurriculumUnits).
    /// Seeded once with the original roadmap. Without a database it serves the seed data read-only.
    /// </summary>
    public class CurriculumRepository
    {
        private static readonly object Gate = new object();
        private static bool _seeded;

        public CurriculumRepository()
        {
            EnsureSeeded();
        }

        // ---------------- READ ----------------

        public List<CurriculumTrack> GetTracks()
        {
            if (!TrackStore.Enabled) return BuildSeed();

            var tracks = new TrackStore().GetAll().OrderBy(t => t.DisplayOrder).ThenBy(t => t.TrackId).ToList();
            var units = new UnitStore().GetAll();
            foreach (var t in tracks)
            {
                t.Units = units.Where(u => u.TrackId == t.TrackId).OrderBy(u => u.UnitNumber).ToList();
            }
            return tracks;
        }

        public CurriculumTrack GetTrack(int trackId)
        {
            return GetTracks().FirstOrDefault(t => t.TrackId == trackId);
        }

        public CurriculumUnit GetUnit(int unitId)
        {
            return TrackStore.Enabled ? new UnitStore().GetById(unitId) : null;
        }

        public CurriculumKpi GetKpi()
        {
            var tracks = GetTracks();
            var units = tracks.SelectMany(t => t.Units).ToList();
            return new CurriculumKpi
            {
                Tracks = tracks.Count,
                Units = units.Count,
                AverageCoverage = units.Count == 0 ? 0 : units.Average(u => u.CoveragePercent),
                FullyCovered = units.Count(u => u.CoveragePercent >= 100),
                FacultyMentors = new UserRepository().GetUsersByRole("Faculty")
                    .Count(u => string.Equals(u.AccountStatus, "Active", StringComparison.OrdinalIgnoreCase))
            };
        }

        // ---------------- CREATE / UPDATE ----------------

        public bool SaveTrack(CurriculumTrack track, out string error)
        {
            error = Check(track == null ? "Track details are required." : null);
            if (error != null) return false;
            if (string.IsNullOrWhiteSpace(track.Title)) { error = "Track title is required."; return false; }

            track.Title = track.Title.Trim();
            track.Subtitle = string.IsNullOrWhiteSpace(track.Subtitle) ? null : track.Subtitle.Trim();

            var store = new TrackStore();
            if (track.TrackId == 0)
            {
                if (track.DisplayOrder == 0) track.DisplayOrder = store.GetAll().Select(t => t.DisplayOrder).DefaultIfEmpty(0).Max() + 1;
                store.Add(track);
                return true;
            }

            if (!store.Update(track)) { error = "Track not found."; return false; }
            return true;
        }

        public bool SaveUnit(CurriculumUnit unit, out string error)
        {
            error = Check(unit == null ? "Unit details are required." : null);
            if (error != null) return false;
            if (string.IsNullOrWhiteSpace(unit.Title)) { error = "Unit title is required."; return false; }
            if (unit.CoveragePercent < 0 || unit.CoveragePercent > 100) { error = "Coverage must be between 0 and 100."; return false; }
            if (new TrackStore().GetById(unit.TrackId) == null) { error = "Track not found."; return false; }

            unit.Title = unit.Title.Trim();
            var store = new UnitStore();
            if (unit.UnitId == 0)
            {
                if (unit.UnitNumber <= 0)
                {
                    unit.UnitNumber = store.Find(u => u.TrackId == unit.TrackId).Select(u => u.UnitNumber).DefaultIfEmpty(0).Max() + 1;
                }
                store.Add(unit);
                return true;
            }

            if (unit.UnitNumber <= 0) { error = "Unit number must be positive."; return false; }
            if (!store.Update(unit)) { error = "Unit not found."; return false; }
            return true;
        }

        // ---------------- DELETE ----------------

        public bool DeleteTrack(int trackId, out string error)
        {
            error = Check(null);
            if (error != null) return false;
            if (!new TrackStore().Delete(trackId)) { error = "Track not found."; return false; }   // units cascade
            return true;
        }

        public bool DeleteUnit(int unitId, out string error)
        {
            error = Check(null);
            if (error != null) return false;
            if (!new UnitStore().Delete(unitId)) { error = "Unit not found."; return false; }
            return true;
        }

        // ---------------- SEED ----------------

        private static string Check(string existingError)
        {
            if (existingError != null) return existingError;
            return TrackStore.Enabled ? null : "The database is not reachable, so the curriculum is read-only.";
        }

        private static void EnsureSeeded()
        {
            if (_seeded) return;
            lock (Gate)
            {
                if (_seeded) return;
                try
                {
                    if (TrackStore.Enabled)
                    {
                        var seed = BuildSeed();
                        if (new TrackStore().SeedIfEmpty(seed))
                        {
                            new UnitStore().SeedIfEmpty(seed.SelectMany(t => t.Units).ToList());
                        }
                    }
                }
                catch { /* seeding failure leaves the tables as they were */ }
                _seeded = true;
            }
        }

        private static List<CurriculumTrack> BuildSeed()
        {
            int unitId = 0;
            CurriculumTrack Track(int id, string title, string subtitle, params object[][] units)
            {
                var t = new CurriculumTrack { TrackId = id, Title = title, Subtitle = subtitle, DisplayOrder = id };
                int n = 0;
                foreach (var x in units)
                {
                    t.Units.Add(new CurriculumUnit
                    {
                        UnitId = ++unitId, TrackId = id, UnitNumber = ++n,
                        Title = (string)x[0], CoveragePercent = (int)x[1]
                    });
                }
                return t;
            }

            return new List<CurriculumTrack>
            {
                Track(1, "Quantitative & Mathematical Reasoning", "Foundation for Tier 1 Online Screening Assessments",
                    new object[] { "Number Systems, LCM/HCF & Divisibility", 100 },
                    new object[] { "Time & Work, Pipes & Cisterns", 100 },
                    new object[] { "Time, Speed, Distance & Relative Motion", 100 },
                    new object[] { "Probability, Permutations & Combinations", 85 }),
                Track(2, "Data Structures & Algorithmic Mastery", "Core Problem-Solving Track for Product Engineering Companies",
                    new object[] { "Arrays, Two Pointers & Sliding Window", 100 },
                    new object[] { "Trees, Binary Search Trees & Tries", 100 },
                    new object[] { "Graphs (BFS/DFS, Dijkstra, Topo Sort)", 90 },
                    new object[] { "Dynamic Programming & Memoization Patterns", 78 }),
                Track(3, "Computer Systems, OS & DBMS", "Technical Core Essentials for Campus Technical Interviews",
                    new object[] { "Operating Systems (Concurrency, Virtual Memory)", 100 },
                    new object[] { "DBMS (Indexing, Normalization, ACID Transactions)", 100 },
                    new object[] { "Computer Networks (TCP/IP, HTTP/3, Routing)", 95 },
                    new object[] { "Object Oriented Design & SOLID Principles", 100 }),
                Track(4, "Verbal Communication & HR Behavioral Fit", "Leadership Principles, STAR Method, and Resume Polish",
                    new object[] { "ATS-Optimized Resume Engineering", 100 },
                    new object[] { "Behavioral Competency & Amazon 16 Principles", 100 },
                    new object[] { "Group Discussion Strategy & Case Study Pitch", 88 },
                    new object[] { "Executive Communication & Offer Negotiation", 92 })
            };
        }
    }
}
