using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace District78.Editor
{
    [InitializeOnLoad]
    internal static class DistrictRevisionBackup
    {
        const string AttemptKey = "District78.Install.v13.Attempted";
        static DistrictRevisionBackup()
        {
            EditorApplication.playModeStateChanged += OnPlay;
            EditorApplication.delayCall += AutoInstall;
        }

        static void AutoInstall()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                EditorApplication.delayCall += AutoInstall;
                return;
            }
            if (EditorApplication.isPlayingOrWillChangePlaymode || Application.isBatchMode) return;
            if (SessionState.GetBool(AttemptKey, false)) return;
            var scene = EditorSceneManager.GetActiveScene();
            bool legacy = scene.path.StartsWith("Assets/District78/", StringComparison.Ordinal) || Directory.Exists("Assets/District78/Generated");
            bool canonical = scene.path == DistrictProjectBuilder.ScenePath;
            if (!legacy && !canonical) return;
            if (!legacy && DistrictProjectBuilder.CurrentSceneExists()) return;
            if (scene.isDirty)
            {
                Debug.LogWarning("[District78 v0.12.1] Save your open scene, then select INSTALL UPDATE v0.12.1.");
                return;
            }
            SessionState.SetBool(AttemptKey, true);
            Debug.Log("[District78 v0.12.1] Old project detected. Installing current Yard.");
            DistrictProjectBuilder.OpenOrInstall();
        }

        static void OnPlay(PlayModeStateChange state)
        {
            if (state != PlayModeStateChange.ExitingEditMode) return;
            if (EditorSceneManager.GetActiveScene().path == DistrictProjectBuilder.ScenePath && DistrictProjectBuilder.CurrentSceneExists()) return;
            EditorApplication.isPlaying = false;
            Debug.LogWarning("[District78 v0.12.1] Old/wrong scene. Installing the current Yard; press Play again after successful setup.");
            EditorApplication.delayCall += InstallAfterExit;
        }

        static void InstallAfterExit()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            DistrictProjectBuilder.OpenOrInstall();
        }

        public static void Copy()
        {
            string target = Path.Combine(".district78-backup", "revision-" + DateTime.Now.ToString("yyyyMMdd-HHmmss-fff"));
            foreach (string folder in new[] { "Scenes", "Materials", "Textures", "Meshes", "Sprites", "Prefabs", "Audio", "Animations", "Navigation" })
            {
                string source = Path.Combine("Assets", folder);
                if (!Directory.Exists(source)) continue;
                foreach (string file in Directory.GetFiles(source, "*", SearchOption.AllDirectories))
                {
                    string dest = Path.Combine(target, file);
                    Directory.CreateDirectory(Path.GetDirectoryName(dest));
                    File.Copy(file, dest, false);
                }
            }
            Debug.Log("[District78] Previous scene/assets copied to " + target);
        }
    }
}
