using System.IO;
using UnityEditor;
using UnityEngine;

namespace District78.Editor
{
    // Stable menu entries do not depend on the display version of the builder.
    [InitializeOnLoad]
    internal static class D78InstallMenu
    {
        const string SessionKey = "District78.Editor.v0172.Loaded";
        static D78InstallMenu()
        {
            if (SessionState.GetBool(SessionKey, false)) return;
            SessionState.SetBool(SessionKey, true);
            EditorApplication.delayCall += Report;
        }

        [MenuItem("Tools/District 78/INSTALL LATEST (force rebuild)", false, -10)]
        [MenuItem("District78/Install v0.17.2 (force rebuild)", false, 0)]
        public static void Install()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogWarning("[District78] Stop Play Mode before installing.");
                return;
            }
            Debug.Log("[District78] Force installing revision " + DistrictProjectBuilder.Revision);
            DistrictProjectBuilder.ForceInstallCurrent();
        }

        [MenuItem("District78/Check loaded version", false, 10)]
        [MenuItem("Tools/District 78/Check loaded version", false, 40)]
        public static void Report()
        {
            string root = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
            Debug.Log("[District78] Editor installer v0.17.2 loaded; builder revision " +
                      DistrictProjectBuilder.Revision + "; project root: " + root +
                      "; current generated scene: " + DistrictProjectBuilder.CurrentSceneExists());
        }
    }
}
