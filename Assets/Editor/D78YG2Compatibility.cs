using System;
using System.IO;
using System.Reflection;
using System.Linq;
using UnityEditor;
using UnityEngine;
namespace District78.EditorTools
{
    [InitializeOnLoad]
    public static class D78YG2Compatibility
    {
        static D78YG2Compatibility(){EditorApplication.delayCall+=Configure;}
        static Type Find(string name)=>AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType(name,false)).FirstOrDefault(t=>t!=null);
        const string Root="Assets/PluginYourGames";
        [MenuItem("Tools/District 78/Configure YG2 ads")]
        public static void Configure()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)return;
            var yg=Find("YG.YG2");var infoType=Find("YG.InfoYG");
            if(yg==null||infoType==null){Debug.LogError("[D78] YG2 core type not found. Check installed core in "+Root+". No defines added.");return;}
            foreach(string module in new[]{"InterstitialAdv","RewardedAdv"})
                if(!Directory.Exists(Root+"/Modules/"+module)){Debug.LogError("[D78] Missing YG2 module "+module+". Import it using official YG2 module manager.");return;}
            try{
                var info=infoType.GetMethod("Inst",BindingFlags.Public|BindingFlags.Static)?.Invoke(null,null) as ScriptableObject;
                if(info==null){Debug.LogError("[D78] InfoYG unavailable.");return;}
                var so=new SerializedObject(info);
                var platform=so.FindProperty("Basic.platform");
                var asset=AssetDatabase.LoadMainAssetAtPath(Root+"/Platforms/YandexGames/YandexGames.asset");
                if(platform==null||asset==null){Debug.LogError("[D78] YandexGames platform asset missing or incompatible. Select YandexGames in YG2 settings.");return;}
                bool platformChanged=platform.objectReferenceValue!=asset;
                platform.objectReferenceValue=asset;
                var auto=so.FindProperty("Basic.autoDefineSymbols");if(auto!=null)auto.boolValue=true;
                SetInt(so,"InterstitialAdv.interAdvInterval",0);
                SetBool(so,"InterstitialAdv.showFirstAdv",true);
                SetBool(so,"Basic.logInEditor",true);
                SetInt(so,"Simulation.advIntervalSimulation",0);
                SetBool(so,"Simulation.enableInterAdv",true);
                var payType=Find("YG.Utils.Pay.PaymentTransaction");
                bool safe=payType!=null&&yg.GetField("onPurchaseReceived")!=null&&yg.GetField("onGetPendingPurchases")!=null&&yg.GetField("onPurchaseConsumed")!=null&&yg.GetField("onPurchaseConsumeFailed")!=null&&yg.GetMethod("GetPendingPurchases",Type.EmptyTypes)!=null&&yg.GetMethod("ConsumePurchaseByToken",new[]{typeof(string)})!=null&&yg.GetMethod("SaveProgress",new[]{typeof(Action<bool>)})!=null;
                if(safe){SetBool(so,"Payments.AutoConsume",false);SetBool(so,"Storage.saveCloud",true);SetBool(so,"Storage.saveLocal",false);SetBool(so,"Basic.syncInitSDK",true);}
                bool dirty=so.ApplyModifiedProperties();
                if(dirty){EditorUtility.SetDirty(info);AssetDatabase.SaveAssets();}
                if(platformChanged)infoType.GetMethod("SetPlatform",BindingFlags.Public|BindingFlags.Static)?.Invoke(null,new object[]{"YandexGamesPlatform"});
                var defs=Find("YG.EditorScr.DefineSymbols");
                defs?.GetMethod("UpdateDefineSymbols",BindingFlags.Public|BindingFlags.Static)?.Invoke(null,null);
                // Restore only the native WebGL libraries disabled by the recovery commit.
                foreach(var path in AssetDatabase.GetAllAssetPaths()){
                    if(!path.StartsWith(Root+"/")||!path.EndsWith(".jslib"))continue;
                    var pi=AssetImporter.GetAtPath(path) as PluginImporter;
                    if(pi==null||pi.GetCompatibleWithPlatform(BuildTarget.WebGL))continue;
                    if(path.Contains("/Platforms/")&&!path.Contains("/Platforms/YandexGames/"))continue;
                    pi.SetCompatibleWithPlatform(BuildTarget.WebGL,true);pi.SaveAndReimport();
                }
                var group=BuildTargetGroup.WebGL;var flags=PlayerSettings.GetScriptingDefineSymbolsForGroup(group).Split(';').Where(x=>!string.IsNullOrEmpty(x)).ToList();bool present=flags.Contains("D78_YG2_SAFE_PAY");if(present!=safe){flags.RemoveAll(x=>x=="D78_YG2_SAFE_PAY");if(safe)flags.Add("D78_YG2_SAFE_PAY");PlayerSettings.SetScriptingDefineSymbolsForGroup(group,string.Join(";",flags));}Debug.Log("[D78 PAY] Confirmed transaction API available="+safe);
                if(Directory.Exists("Assets/WebGLTemplates/YandexGames"))PlayerSettings.WebGL.template="PROJECT:YandexGames";
                Debug.Log("[D78] YG2 configured via official platform/define manager. Active target="+EditorUserBuildSettings.activeBuildTarget+"; WebGL defines="+PlayerSettings.GetScriptingDefineSymbolsForGroup(BuildTargetGroup.WebGL));
#if YandexGamesPlatform_yg && InterstitialAdv_yg && RewardedAdv_yg
                Debug.Log("[D78] Advertising API compiled and active.");
#else
                Debug.LogWarning("[D78] Advertising API not compiled yet. Check module manager and wait for Unity recompilation. Current target defines="+PlayerSettings.GetScriptingDefineSymbolsForGroup(EditorUserBuildSettings.selectedBuildTargetGroup));
#endif
            }catch(Exception e){Debug.LogException(e);}
        }
        static void SetInt(SerializedObject so,string name,int value){var p=so.FindProperty(name);if(p!=null)p.intValue=value;else Debug.LogWarning("[D78] Missing YG2 setting "+name);}
        static void SetBool(SerializedObject so,string name,bool value){var p=so.FindProperty(name);if(p!=null)p.boolValue=value;else Debug.LogWarning("[D78] Missing YG2 setting "+name);}
    }
}
