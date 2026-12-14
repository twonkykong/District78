using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
namespace District78.EditorTools
{
    [InitializeOnLoad]
    public static class D78YG2Compatibility
    {
        const string Define="D78_YG2_TOKEN_API";
        static D78YG2Compatibility(){EditorApplication.delayCall+=Check;}
        [MenuItem("Tools/District 78/Check YG2 compatibility")]
        public static void Check()
        {
            string root="Assets/PluginYourGames/Modules/";
            string pay=root+"Payments/Scripts/Payments_yg.cs",storage=root+"Storage/Scripts/Storage_yg.cs";
            bool compatible=false;
            if(File.Exists(pay)&&File.Exists(storage))
            {
                string p=File.ReadAllText(pay),s=File.ReadAllText(storage);
                compatible=p.Contains("namespace YG.Utils.Pay")&&p.Contains("class PaymentTransaction")&&p.Contains("onPurchaseReceived")&&p.Contains("ConsumePurchaseByToken")&&p.Contains("GetPendingPurchases")&&s.Contains("SaveProgress(Action<bool>");
            }
            var group=BuildTargetGroup.WebGL;
            var defs=PlayerSettings.GetScriptingDefineSymbolsForGroup(group).Split(';').Where(x=>!string.IsNullOrWhiteSpace(x)).ToList();
            bool present=defs.Contains(Define);
            if(present!=compatible){defs.RemoveAll(x=>x==Define);if(compatible)defs.Add(Define);PlayerSettings.SetScriptingDefineSymbolsForGroup(group,string.Join(";",defs));}
            if(!compatible&&Directory.Exists(root+"Payments"))Debug.LogWarning("[District78] Installed YG2 Payments/Storage lacks safe transaction API. Paid shop disabled; ads remain available. Run Tools > District 78 > Install YG2 official source to update.");
        }
    }
}
