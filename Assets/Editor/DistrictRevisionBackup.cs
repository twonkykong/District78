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
        static DistrictRevisionBackup(){EditorApplication.playModeStateChanged+=OnPlay;}
        static void OnPlay(PlayModeStateChange state)
        {
            if(state!=PlayModeStateChange.ExitingEditMode)return;
            if(EditorSceneManager.GetActiveScene().path==DistrictProjectBuilder.ScenePath&&DistrictProjectBuilder.CurrentSceneExists())return;
            EditorApplication.isPlaying=false;
            Debug.LogWarning("[District78] Outdated or wrong scene. Run Tools > District 78 > Setup Full Project, then press Play.");
        }
        public static void Copy()
        {
            string target=Path.Combine(".district78-backup","revision-"+DateTime.Now.ToString("yyyyMMdd-HHmmss-fff"));
            foreach(string folder in new[]{"Scenes","Materials","Textures","Meshes","Sprites","Prefabs","Audio"})
            {
                string source=Path.Combine("Assets",folder);
                if(!Directory.Exists(source))continue;
                foreach(string file in Directory.GetFiles(source,"*",SearchOption.AllDirectories))
                {
                    string dest=Path.Combine(target,file);
                    Directory.CreateDirectory(Path.GetDirectoryName(dest));
                    File.Copy(file,dest,false);
                }
            }
            Debug.Log("[District78] Previous scene/assets copied to "+target);
        }
    }
}
