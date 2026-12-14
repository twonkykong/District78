using UnityEditor;
using UnityEngine;
namespace District78.EditorTools
{
    [InitializeOnLoad]
    public static class D78YG2Compatibility
    {
        static D78YG2Compatibility(){EditorApplication.delayCall+=Configure;}
        [MenuItem("Tools/District 78/Configure YG2 ads")]
        public static void Configure()
        {
#if YandexGamesPlatform_yg && InterstitialAdv_yg && RewardedAdv_yg
            var info=YG.YG2.infoYG;
            if(info==null)return;
            info.InterstitialAdv.interAdvInterval=0;
            info.InterstitialAdv.showFirstAdv=true;
            info.Basic.logInEditor=true;
            info.Simulation.advIntervalSimulation=0;
            info.Simulation.enableInterAdv=true;
            EditorUtility.SetDirty(info);AssetDatabase.SaveAssets();
            PlayerSettings.WebGL.template="PROJECT:YandexGames";
            Debug.Log("[D78] YG2 ads configured: interval 0, first ad enabled, editor logs enabled.");
#else
            Debug.LogWarning("[D78] YG2 YandexGames, InterstitialAdv and RewardedAdv must be active.");
#endif
        }
    }
}
