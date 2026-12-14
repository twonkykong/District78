using System;
using System.Runtime.CompilerServices;
using UnityEngine;
#if YandexGamesPlatform_yg && InterstitialAdv_yg && RewardedAdv_yg
using YG;
#endif

namespace District78
{
    // Game-side reward routing only. All platform calls belong to PluginYG2.
    public sealed class DistrictAds : MonoBehaviour
    {
        public bool NoInterstitial {get;set;}
        public bool Busy {get;private set;}
        public bool Ready {get;private set;}
        public bool HasDeviceInfo {get;private set;}
        public bool TouchDevice {get;private set;}
        float nextInterstitial, nextRewarded;
        bool opened;
        const float InterstitialCooldown=60f, RewardedCooldown=5f;
        public string Language {get;private set;}="";
        public event Action Initialized;
        public bool testRewardInEditor=true;
        Action<bool> completion;
        bool rewarded, earned;
        string rewardId, placement;
        int serial;
        float deadline;
        void Start()
        {
#if YandexGamesPlatform_yg && InterstitialAdv_yg && RewardedAdv_yg
            YG2.onGetSDKData+=SdkReady;
            if(YG2.isSDKEnabled)SdkReady();
#else
            Debug.LogWarning("[D78] Select YandexGames and enable YG2 InterstitialAdv and RewardedAdv modules. Ads disabled.");
            Initialized?.Invoke();
#endif
        }
#if YandexGamesPlatform_yg && InterstitialAdv_yg && RewardedAdv_yg
        void SdkReady()
        {
            if(Ready)return;
            YG2.infoYG.InterstitialAdv.interAdvInterval=60;
            YG2.infoYG.InterstitialAdv.showFirstAdv=true;
#if UNITY_EDITOR
            YG2.infoYG.Simulation.advIntervalSimulation=60;
#endif
#if EnvirData_yg
            Language=YG2.envir.language;
            HasDeviceInfo=true; TouchDevice=YG2.envir.isMobile||YG2.envir.isTablet;
#endif
            Ready=true;
            YG2.onOpenAnyAdv+=Opened;
            YG2.onCloseAnyAdv+=Closed;
            YG2.onErrorAnyAdv+=Failed;
            YG2.onRewardAdv+=Reward;
            Debug.Log("[D78 YG2] SDK ready; interval=60");
            Initialized?.Invoke();
        }
        void Opened(){if(!Busy)return;opened=true;deadline=Time.realtimeSinceStartup+180;Debug.Log("[D78 YG2] Open "+placement);}
        void Closed(){Debug.Log("[D78 YG2] Close "+placement);Finish(earned);}
        void Failed(){Debug.LogWarning("[D78 YG2] Error "+placement);if(!opened)Finish(false);}
        void Reward(string id){Debug.Log("[D78 YG2] Reward "+id);if(Busy&&rewarded&&id==rewardId)earned=true;}
        void OnDestroy(){YG2.onGetSDKData-=SdkReady;YG2.onOpenAnyAdv-=Opened;YG2.onCloseAnyAdv-=Closed;YG2.onErrorAnyAdv-=Failed;YG2.onRewardAdv-=Reward;}
#endif
        public void MarkReady()
        {
#if YandexGamesPlatform_yg && InterstitialAdv_yg && RewardedAdv_yg
            if(Ready)YG2.GameReadyAPI();
#endif
        }
        public void Gameplay(bool active)
        {
#if YandexGamesPlatform_yg && InterstitialAdv_yg && RewardedAdv_yg
            if(!Ready)return;
            if(active)YG2.GameplayStart();else YG2.GameplayStop();
#endif
        }
        public void Interstitial(Action continuation=null,[CallerMemberName] string source="")
        {
#if YandexGamesPlatform_yg && InterstitialAdv_yg && RewardedAdv_yg
            if(Busy)return;
            if(Ready&&!NoInterstitial&&!YG2.nowAdsShow&&YG2.isTimerAdvCompleted&&Time.realtimeSinceStartup>=nextInterstitial)
            {
                Begin(false,_=>continuation?.Invoke(),source);
                try{YG2.InterstitialAdvShow();}catch(Exception e){Debug.LogException(e);Finish(false);}
                return;
            }
#endif
            Debug.Log("[D78 YG2] Interstitial skipped: "+source);continuation?.Invoke();
        }
        public void Rewarded(Action<bool> callback,[CallerMemberName] string source="")
        {
#if YandexGamesPlatform_yg && InterstitialAdv_yg && RewardedAdv_yg
            if(Busy)return;
            if(Ready&&!YG2.nowAdsShow&&Time.realtimeSinceStartup>=nextRewarded)
            {
                Begin(true,callback,source);
                try{YG2.RewardedAdvShow(rewardId);}catch(Exception e){Debug.LogException(e);Finish(false);}
                return;
            }
#endif
            Debug.LogWarning("[D78 YG2] Rewarded unavailable: "+source);callback?.Invoke(false);
        }
        void Begin(bool reward,Action<bool> callback,string source)
        {
            Busy=true;opened=false;rewarded=reward;earned=false;completion=callback;placement=source;
            rewardId="d78_"+(++serial);deadline=Time.realtimeSinceStartup+8;
            Gameplay(false);Debug.Log("[D78 YG2] Request "+source+" reward="+reward+" id="+rewardId);
        }
        void Update()
        {
            if(!Busy||Time.realtimeSinceStartup<deadline)return;
#if YandexGamesPlatform_yg && InterstitialAdv_yg && RewardedAdv_yg
            if(YG2.nowAdsShow)return;
#endif
            Debug.LogWarning("[D78 YG2] No completion callback: "+placement);Finish(false);
        }
        void Finish(bool ok)
        {
            if(!Busy)return;Busy=false;
            if(rewarded)nextRewarded=Time.realtimeSinceStartup+RewardedCooldown;
            nextInterstitial=Time.realtimeSinceStartup+InterstitialCooldown;
            var cb=completion;completion=null;
            Debug.Log("[D78 YG2] Finished "+placement+" reward="+(rewarded&&ok));
            cb?.Invoke(rewarded&&ok);
        }
    }
}
