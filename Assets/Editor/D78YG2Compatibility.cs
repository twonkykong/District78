using System.IO;
using UnityEditor;
using UnityEngine;
namespace District78.EditorTools
{
    [InitializeOnLoad]
    public static class D78YG2Compatibility
    {
        static D78YG2Compatibility(){EditorApplication.delayCall+=Check;}
        [MenuItem("Tools/District 78/Check YG2 compatibility")]
        public static void Check()
        {
            // The root asmdef disables legacy source without moving user files.
            // Disable separately imported native plugins as well.
            bool changed=false;
            foreach(var path in AssetDatabase.GetAllAssetPaths())
            {
                if(!path.StartsWith("Assets/PluginYourGames/"))continue;
                var importer=AssetImporter.GetAtPath(path) as PluginImporter;
                if(importer==null)continue;
                bool dirty=importer.GetCompatibleWithAnyPlatform()||importer.GetCompatibleWithEditor()||importer.GetCompatibleWithPlatform(BuildTarget.WebGL);
                if(!dirty)continue;
                importer.SetCompatibleWithAnyPlatform(false);
                importer.SetCompatibleWithEditor(false);
                importer.SetCompatibleWithPlatform(BuildTarget.WebGL,false);
                importer.SaveAndReimport();changed=true;
            }
            if(PlayerSettings.WebGL.template=="PROJECT:YandexGames"||PlayerSettings.WebGL.template=="PROJECT:EmptyWebGL")PlayerSettings.WebGL.template="PROJECT:District78";
            if(changed)Debug.Log("[District78] Legacy YG2 native plugins disabled; original files retained.");
        }
    }
}
