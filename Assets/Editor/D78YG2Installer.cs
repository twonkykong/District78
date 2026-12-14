using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Networking;

namespace District78.EditorTools
{
    public static class D78YG2Installer
    {
        const string Revision = "c657edf8b79bcd15d5ce25ac36c3af2e76c1edb9";
        [MenuItem("Tools/District 78/Install YG2 official source")]
        public static void Install()
        {
            bool repair = Directory.Exists("Assets/PluginYourGames");
            if(repair && !EditorUtility.DisplayDialog("Update YG2","Replace selected official YG2 source files with the pinned compatible revision? A backup will be placed outside Assets. Your game saves will not be deleted.","Update","Cancel"))return;
            string zip = Path.Combine(Path.GetTempPath(), "D78-YG2-"+Revision+".zip");
            try
            {
                using (var request = UnityWebRequest.Get("https://codeload.github.com/JustPlay-Max/Unity-PluginYG-2/zip/"+Revision))
                {
                    request.downloadHandler = new DownloadHandlerFile(zip);
                    request.timeout = 120;
                    var op = request.SendWebRequest();
                    while (!op.isDone)
                    {
                        if (EditorUtility.DisplayCancelableProgressBar("PluginYG2", "Downloading official pinned source", request.downloadProgress))
                        { request.Abort(); return; }
                        System.Threading.Thread.Sleep(50);
                    }
                    if(request.result != UnityWebRequest.Result.Success) throw new IOException(request.error);
                }
                if(repair){string backup=Path.GetFullPath("D78_YG2_Backups/"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(backup);ZipFile.CreateFromDirectory("Assets/PluginYourGames",Path.Combine(backup,"PluginYourGames.zip"));}
                using(var archive=ZipFile.OpenRead(zip))
                {
                    string[] modules={"InterstitialAdv","RewardedAdv","Payments","Storage","Authorization","Localization","EnvirData"};
                    foreach(var entry in archive.Entries)
                    {
                        int slash=entry.FullName.IndexOf('/');
                        if(slash<0 || string.IsNullOrEmpty(entry.Name))continue;
                        string p=entry.FullName.Substring(slash+1);
                        bool core=p.StartsWith("Assets/PluginYourGames/Scripts/")||p.StartsWith("Assets/PluginYourGames/Platforms/")||p=="Assets/PluginYourGames.meta"||p=="Assets/PluginYourGames/Scripts.meta"||p=="Assets/PluginYourGames/Platforms.meta"||p=="Assets/PluginYourGames/Modules.meta"||p=="Assets/PluginYourGames/Version.txt"||p=="Assets/PluginYourGames/Third-Party Notices.txt";
                        bool mod=modules.Any(m=>p.StartsWith("Assets/PluginYourGames/Modules/"+m+"/")||p=="Assets/PluginYourGames/Modules/"+m+".meta");
                        bool template=p.StartsWith("Assets/WebGLTemplates/YandexGames/")||p=="Assets/WebGLTemplates/YandexGames.meta"||p.StartsWith("Assets/WebGLTemplates/EmptyWebGL/")||p=="Assets/WebGLTemplates/EmptyWebGL.meta";
                        if(!core&&!mod&&!template)continue;
                        string destination=Path.GetFullPath(p);
                        string root=Path.GetFullPath("Assets")+Path.DirectorySeparatorChar;
                        if(!destination.StartsWith(root,StringComparison.Ordinal))throw new IOException("Invalid archive path");
                        Directory.CreateDirectory(Path.GetDirectoryName(destination));
                        entry.ExtractToFile(destination,true);
                    }
                    var license=archive.Entries.FirstOrDefault(e=>e.FullName.EndsWith("/LICENSE")&&e.FullName.Count(c=>c=='/')==1);
                    if(license!=null)license.ExtractToFile("Assets/PluginYourGames/LICENSE.txt",true);
                }
                Debug.Log("YG2 pinned source installed. After compilation the compatibility checker enables the token API when available.");
            }
            catch(Exception e){Debug.LogError("YG2 install failed: "+e);}
            finally{EditorUtility.ClearProgressBar();if(File.Exists(zip))File.Delete(zip);AssetDatabase.Refresh();}
        }
    }
}
