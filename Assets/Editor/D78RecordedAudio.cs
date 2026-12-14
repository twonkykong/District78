using System;
using System.IO;
using System.Net;
using UnityEditor;
using UnityEngine;
namespace District78.Editor
{
    internal static class D78RecordedAudio
    {
        // Selected CC0 Kenney audio files. Download occurs only in the editor.
        // No network requests or archive downloads in the published game.
        const string Root="Assets/Audio/Recorded";
        const string Base="https://raw.githubusercontent.com/Mcamento8/open-game-sfx-index/main/audio/";
        static readonly string[] Files={
            "impact-sounds/footstep_grass_000.ogg","impact-sounds/footstep_concrete_000.ogg","impact-sounds/footstep_wood_000.ogg",
            "impact-sounds/impactMetal_medium_000.ogg","impact-sounds/impactSoft_heavy_000.ogg","rpg-audio/cloth1.ogg",
            "impact-sounds/impactWood_heavy_000.ogg","rpg-audio/cloth2.ogg","impact-sounds/impactMetal_heavy_001.ogg","rpg-audio/doorOpen_1.ogg",
            "impact-sounds/impactSoft_medium_001.ogg","rpg-audio/handleCoins2.ogg","rpg-audio/cloth3.ogg",null,null,null,null,
            "impact-sounds/impactBell_heavy_002.ogg","impact-sounds/impactWood_light_000.ogg","rpg-audio/handleCoins.ogg",null,"rpg-audio/cloth4.ogg",
            "interface-sounds/open_002.ogg","interface-sounds/select_001.ogg","interface-sounds/question_001.ogg","interface-sounds/confirmation_001.ogg","interface-sounds/confirmation_004.ogg","interface-sounds/click_003.ogg","impact-sounds/footstep_concrete_001.ogg","interface-sounds/bong_001.ogg","interface-sounds/confirmation_002.ogg","interface-sounds/tick_001.ogg","interface-sounds/pluck_001.ogg","interface-sounds/confirmation_003.ogg"
        };
        internal static AudioClip[] Load()
        {
            var clips=new AudioClip[Files.Length];
            for(int i=0;i<Files.Length;i++)if(Files[i]!=null){string path=Root+"/"+i+".ogg";Configure(path);clips[i]=AssetDatabase.LoadAssetAtPath<AudioClip>(path);}
            string bird=Root+"/13.ogg";Configure(bird);clips[13]=AssetDatabase.LoadAssetAtPath<AudioClip>(bird);
            return clips;
        }
        static void Configure(string path)
        {
            var importer=AssetImporter.GetAtPath(path) as AudioImporter;if(!importer)return;
            var settings=importer.defaultSampleSettings;
            if(importer.forceToMono&&settings.compressionFormat==AudioCompressionFormat.Vorbis&&Mathf.Abs(settings.quality-.38f)<.001f&&settings.sampleRateSetting==AudioSampleRateSetting.OverrideSampleRate&&settings.sampleRateOverride==22050)return;
            importer.forceToMono=true;settings.compressionFormat=AudioCompressionFormat.Vorbis;settings.quality=.38f;settings.sampleRateSetting=AudioSampleRateSetting.OverrideSampleRate;settings.sampleRateOverride=22050;importer.defaultSampleSettings=settings;importer.SaveAndReimport();
        }
        [MenuItem("Tools/District 78/Download CC0 sound effects",false,32)]
        public static void Download()
        {
            Directory.CreateDirectory(Root);int count=0;
            for(int i=0;i<Files.Length;i++)
            {
                if(Files[i]==null&&i!=13)continue;string path=Root+"/"+i+".ogg";
                try
                {
                    if(!File.Exists(path))
                    {
                        var request=(HttpWebRequest)WebRequest.Create(i==13?"https://upload.wikimedia.org/wikipedia/commons/a/aa/Joseph_Sardin_-_Passer_domesticus_tschilp_call.oga":Base+Files[i]);request.UserAgent="District78Editor/0.16 (CC0 game audio import)";request.Timeout=5000;request.ReadWriteTimeout=5000;
                        using(var response=request.GetResponse())using(var stream=response.GetResponseStream())using(var memory=new MemoryStream())
                        {stream.CopyTo(memory);var bytes=memory.ToArray();if(bytes.Length<4||bytes.Length>200000||bytes[0]!=79||bytes[1]!=103||bytes[2]!=103||bytes[3]!=83)throw new IOException("Invalid OGG");File.WriteAllBytes(path,bytes);}
                    }
                    AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
                    var importer=AssetImporter.GetAtPath(path) as AudioImporter;
                    if(importer){importer.forceToMono=true;var settings=importer.defaultSampleSettings;settings.compressionFormat=AudioCompressionFormat.Vorbis;settings.quality=.38f;settings.sampleRateSetting=AudioSampleRateSetting.OverrideSampleRate;settings.sampleRateOverride=22050;importer.defaultSampleSettings=settings;importer.SaveAndReimport();count++;}
                }
                catch(Exception e){Debug.LogWarning("[District78] Audio "+Files[i]+": "+e.Message);}
            }
            Debug.Log("[District78] Imported "+count+" CC0 clips. Rebuild scene to link clips. Missing clips use procedural fallback.");
        }
    }
}
