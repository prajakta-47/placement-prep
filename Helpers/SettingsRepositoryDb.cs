using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using PlacementPrep.Models;

namespace PlacementPrep.Helpers
{
    /// <summary>
    /// Database-backed SettingsRepository using ADO.NET via Models.DbHelper.
    /// Implements the same interface as in-memory SettingsRepository for drop-in replacement.
    /// Uses a simple key-value table (Settings) if available, otherwise in-memory fallback.
    /// </summary>
    public class SettingsRepositoryDb
    {
        private static readonly object SyncLock = new object();
        private static PlatformSettingsItem _cachedSettings;

        public PlatformSettingsItem GetSettings()
        {
            lock (SyncLock)
            {
                if (_cachedSettings != null)
                {
                    return CloneSettings(_cachedSettings);
                }

                // Try to load from database
                _cachedSettings = LoadFromDatabase() ?? GetDefaultSettings();
                return CloneSettings(_cachedSettings);
            }
        }

        public void SaveSettings(PlatformSettingsItem item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));

            lock (SyncLock)
            {
                item.LastUpdated = DateTime.UtcNow;
                SaveToDatabase(item);
                _cachedSettings = CloneSettings(item);
            }
        }

        private PlatformSettingsItem LoadFromDatabase()
        {
            try
            {
                using (var conn = DbHelper.GetOpenConnection())
                using (var cmd = conn.CreateCommand())
                {
                    // Check if Settings table exists
                    cmd.CommandText = "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Settings'";
                    var tableExists = Convert.ToInt32(cmd.ExecuteScalar()) > 0;

                    if (!tableExists)
                    {
                        return null;
                    }

                    cmd.CommandText = @"
                        SELECT SettingKey, SettingValue
                        FROM dbo.Settings
                        WHERE SettingKey IN (
                            'UniversityName', 'PlacementCellEmail', 'CampusAddress', 'AccreditationStatus',
                            'DirectorName', 'ActivePlacementYear', 'TargetGraduationBatch', 'DefaultMinCgpaThreshold',
                            'DefaultTestDurationMinutes', 'NegativeMarkingFactor', 'TabSwitchLimit',
                            'WebcamProctoringPreference', 'FullscreenLockdownEnabled', 'NotifyDriveAnnouncements',
                            'NotifyCandidateShortlists', 'NotifyInterviewInvites', 'NotifyDailyAdminDigest'
                        )";

                    var settings = new PlatformSettingsItem();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var key = reader.GetString(0);
                            var value = reader.GetString(1);
                            SetSettingValue(settings, key, value);
                        }
                    }

                    // Load LastUpdated
                    cmd.CommandText = "SELECT TOP 1 SettingValue FROM dbo.Settings WHERE SettingKey = 'LastUpdated'";
                    var lastUpdated = cmd.ExecuteScalar() as string;
                    if (!string.IsNullOrEmpty(lastUpdated))
                    {
                        DateTime.TryParse(lastUpdated, out var dt);
                        settings.LastUpdated = dt;
                    }

                    return settings;
                }
            }
            catch
            {
                return null;
            }
        }

        private void SaveToDatabase(PlatformSettingsItem item)
        {
            try
            {
                using (var conn = DbHelper.GetOpenConnection())
                using (var cmd = conn.CreateCommand())
                {
                    // Check if Settings table exists
                    cmd.CommandText = "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Settings'";
                    var tableExists = Convert.ToInt32(cmd.ExecuteScalar()) > 0;

                    if (!tableExists)
                    {
                        // Create Settings table
                        cmd.CommandText = @"
                            CREATE TABLE dbo.Settings (
                                SettingKey NVARCHAR(100) PRIMARY KEY,
                                SettingValue NVARCHAR(MAX) NOT NULL,
                                UpdatedAt DATETIME NOT NULL DEFAULT GETUTCDATE()
                            )";
                        cmd.ExecuteNonQuery();
                    }

                    // Upsert all settings
                    var settingsDict = GetSettingsDictionary(item);
                    settingsDict["LastUpdated"] = item.LastUpdated.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");

                    foreach (var kvp in settingsDict)
                    {
                        cmd.CommandText = @"
                            MERGE dbo.Settings AS target
                            USING (SELECT @Key AS SettingKey, @Value AS SettingValue) AS source
                            ON target.SettingKey = source.SettingKey
                            WHEN MATCHED THEN
                                UPDATE SET SettingValue = source.SettingValue, UpdatedAt = GETUTCDATE()
                            WHEN NOT MATCHED THEN
                                INSERT (SettingKey, SettingValue) VALUES (source.SettingKey, source.SettingValue);";
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@Key", kvp.Key);
                        cmd.Parameters.AddWithValue("@Value", kvp.Value);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch
            {
                // Ignore database errors, keep in-memory
            }
        }

        private Dictionary<string, string> GetSettingsDictionary(PlatformSettingsItem s)
        {
            return new Dictionary<string, string>
            {
                { "UniversityName", s.UniversityName ?? "" },
                { "PlacementCellEmail", s.PlacementCellEmail ?? "" },
                { "CampusAddress", s.CampusAddress ?? "" },
                { "AccreditationStatus", s.AccreditationStatus ?? "" },
                { "DirectorName", s.DirectorName ?? "" },
                { "ActivePlacementYear", s.ActivePlacementYear ?? "" },
                { "TargetGraduationBatch", s.TargetGraduationBatch.ToString() },
                { "DefaultMinCgpaThreshold", s.DefaultMinCgpaThreshold.ToString(CultureInfo.InvariantCulture) },
                { "DefaultTestDurationMinutes", s.DefaultTestDurationMinutes.ToString() },
                { "NegativeMarkingFactor", s.NegativeMarkingFactor.ToString(CultureInfo.InvariantCulture) },
                { "TabSwitchLimit", s.TabSwitchLimit.ToString() },
                { "WebcamProctoringPreference", s.WebcamProctoringPreference ?? "" },
                { "FullscreenLockdownEnabled", s.FullscreenLockdownEnabled.ToString() },
                { "NotifyDriveAnnouncements", s.NotifyDriveAnnouncements.ToString() },
                { "NotifyCandidateShortlists", s.NotifyCandidateShortlists.ToString() },
                { "NotifyInterviewInvites", s.NotifyInterviewInvites.ToString() },
                { "NotifyDailyAdminDigest", s.NotifyDailyAdminDigest.ToString() }
            };
        }

        private void SetSettingValue(PlatformSettingsItem s, string key, string value)
        {
            switch (key)
            {
                case "UniversityName": s.UniversityName = value; break;
                case "PlacementCellEmail": s.PlacementCellEmail = value; break;
                case "CampusAddress": s.CampusAddress = value; break;
                case "AccreditationStatus": s.AccreditationStatus = value; break;
                case "DirectorName": s.DirectorName = value; break;
                case "ActivePlacementYear": s.ActivePlacementYear = value; break;
                case "TargetGraduationBatch": 
                    int batch;
                    if (int.TryParse(value, out batch)) s.TargetGraduationBatch = batch; 
                    break;
                case "DefaultMinCgpaThreshold": 
                    double d1;
                    if (double.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out d1)) s.DefaultMinCgpaThreshold = d1; 
                    break;
                case "DefaultTestDurationMinutes": 
                    int m1;
                    if (int.TryParse(value, out m1)) s.DefaultTestDurationMinutes = m1; 
                    break;
                case "NegativeMarkingFactor": 
                    double d2;
                    if (double.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out d2)) s.NegativeMarkingFactor = d2; 
                    break;
                case "TabSwitchLimit": 
                    int t;
                    if (int.TryParse(value, out t)) s.TabSwitchLimit = t; 
                    break;
                case "WebcamProctoringPreference": s.WebcamProctoringPreference = value; break;
                case "FullscreenLockdownEnabled": 
                    bool b1;
                    if (bool.TryParse(value, out b1)) s.FullscreenLockdownEnabled = b1; 
                    break;
                case "NotifyDriveAnnouncements": 
                    bool b2;
                    if (bool.TryParse(value, out b2)) s.NotifyDriveAnnouncements = b2; 
                    break;
                case "NotifyCandidateShortlists": 
                    bool b3;
                    if (bool.TryParse(value, out b3)) s.NotifyCandidateShortlists = b3; 
                    break;
                case "NotifyInterviewInvites": 
                    bool b4;
                    if (bool.TryParse(value, out b4)) s.NotifyInterviewInvites = b4; 
                    break;
                case "NotifyDailyAdminDigest": 
                    bool b5;
                    if (bool.TryParse(value, out b5)) s.NotifyDailyAdminDigest = b5; 
                    break;
            }
        }

        private PlatformSettingsItem GetDefaultSettings()
        {
            return new PlatformSettingsItem
            {
                UniversityName = "Darshan University",
                PlacementCellEmail = "placement@darshan.ac.in",
                CampusAddress = "Rajkot-Morbi Highway, Rajkot, Gujarat 363650",
                AccreditationStatus = "NAAC A+",
                DirectorName = "Dr. H. D. Mehta",
                ActivePlacementYear = DateTime.UtcNow.Year.ToString(),
                TargetGraduationBatch = DateTime.UtcNow.Year + 1,
                DefaultMinCgpaThreshold = 6.50,
                DefaultTestDurationMinutes = 90,
                NegativeMarkingFactor = 0.25,
                TabSwitchLimit = 3,
                WebcamProctoringPreference = "Required",
                FullscreenLockdownEnabled = true,
                NotifyDriveAnnouncements = true,
                NotifyCandidateShortlists = true,
                NotifyInterviewInvites = true,
                NotifyDailyAdminDigest = true,
                LastUpdated = DateTime.UtcNow
            };
        }

        private static PlatformSettingsItem CloneSettings(PlatformSettingsItem s)
        {
            return new PlatformSettingsItem
            {
                UniversityName = s.UniversityName,
                PlacementCellEmail = s.PlacementCellEmail,
                CampusAddress = s.CampusAddress,
                AccreditationStatus = s.AccreditationStatus,
                DirectorName = s.DirectorName,
                ActivePlacementYear = s.ActivePlacementYear,
                TargetGraduationBatch = s.TargetGraduationBatch,
                DefaultMinCgpaThreshold = s.DefaultMinCgpaThreshold,
                DefaultTestDurationMinutes = s.DefaultTestDurationMinutes,
                NegativeMarkingFactor = s.NegativeMarkingFactor,
                TabSwitchLimit = s.TabSwitchLimit,
                WebcamProctoringPreference = s.WebcamProctoringPreference,
                FullscreenLockdownEnabled = s.FullscreenLockdownEnabled,
                NotifyDriveAnnouncements = s.NotifyDriveAnnouncements,
                NotifyCandidateShortlists = s.NotifyCandidateShortlists,
                NotifyInterviewInvites = s.NotifyInterviewInvites,
                NotifyDailyAdminDigest = s.NotifyDailyAdminDigest,
                LastUpdated = s.LastUpdated
            };
        }
    }
}