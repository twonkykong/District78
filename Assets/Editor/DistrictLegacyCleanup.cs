using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace District78.Editor
{
    internal static class DistrictLegacyCleanup
    {
        const string LegacyRoot = "Assets/District78";

        public static void Archive()
        {
            if (!Directory.Exists(LegacyRoot) || !DistrictProjectBuilder.CurrentSceneExists()) return;
            string backup = Path.Combine(".district78-backup", "legacy-" + DateTime.Now.ToString("yyyyMMdd-HHmmss-fff"));
            string target = Path.Combine(backup, "District78");
            try
            {
                Directory.CreateDirectory(backup);
                Directory.Move(LegacyRoot, target);
                if (File.Exists(LegacyRoot + ".meta")) File.Move(LegacyRoot + ".meta", target + ".meta");
                Debug.Log("[District78 v0.4] Entire obsolete Assets/District78 folder archived to " + target);
            }
            catch (Exception e)
            {
                Debug.LogError("[District78 v0.4] Could not archive legacy folder: " + e);
                throw;
            }
            finally
            {
                AssetDatabase.Refresh();
            }
        }
    }
}
