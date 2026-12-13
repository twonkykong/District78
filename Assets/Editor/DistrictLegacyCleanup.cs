using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace District78.Editor
{
    // Called only after the new canonical scene has been saved or opened.
    internal static class DistrictLegacyCleanup
    {
        const string LegacyRoot = "Assets/District78";
        static readonly string[] OldGenerated = { LegacyRoot + "/Generated", LegacyRoot + "/GeneratedV02" };

        public static void Archive()
        {
            if (!Directory.Exists(LegacyRoot)) return;
            if (!File.Exists("Assets/Scenes/Yard.unity")) return;
            string backup = Path.Combine(".district78-backup", DateTime.Now.ToString("yyyyMMdd-HHmmss-fff"));
            try
            {
                foreach (string source in OldGenerated)
                {
                    if (!Directory.Exists(source)) continue;
                    Directory.CreateDirectory(backup);
                    string target = Path.Combine(backup, Path.GetFileName(source));
                    Directory.Move(source, target);
                    if (File.Exists(source + ".meta")) File.Move(source + ".meta", target + ".meta");
                    Debug.Log("[District78] Archived obsolete generated assets to " + target);
                }
                PruneEmpty(LegacyRoot);
                if (Directory.Exists(LegacyRoot))
                    Debug.LogWarning("[District78] Legacy folder contains other local files. They were not removed; inspect Assets/District78.");
            }
            catch (Exception e)
            {
                Debug.LogWarning("[District78] Legacy cleanup stopped: " + e.Message + ". Existing files were not intentionally overwritten.");
            }
            finally
            {
                AssetDatabase.Refresh();
            }
        }

        static void PruneEmpty(string folder)
        {
            foreach (string child in Directory.GetDirectories(folder)) PruneEmpty(child);
            foreach (string meta in Directory.GetFiles(folder, "*.meta"))
            {
                string asset = meta.Substring(0, meta.Length - 5);
                if (!File.Exists(asset) && !Directory.Exists(asset)) File.Delete(meta);
            }
            if (Directory.GetFileSystemEntries(folder).Length != 0) return;
            Directory.Delete(folder);
            if (File.Exists(folder + ".meta")) File.Delete(folder + ".meta");
        }
    }
}
