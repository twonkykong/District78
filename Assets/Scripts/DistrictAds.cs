#if YandexGamesPlatform_yg && InterstitialAdv_yg && RewardedAdv_yg && Payments_yg && Storage_yg && Authorization_yg
#define D78_YG2
#endif
using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace District78
{
    public sealed class DistrictAds : MonoBehaviour
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void D78Init(string target);
        [DllImport("__Internal")] static extern void D78Ready();
        [DllImport("__Internal")] static extern void D78Gameplay(int active);
        [DllImport("__Internal")] static extern void D78Ad(int reward, int requestId);
#endif
        public bool NoInterstitial {get;set;}
        public bool Busy { get; private set; }
        public bool Ready { get; private set; }
        public string Language { get; private set; } = "";
        public event Action Initialized;
        float nextInterstitial, timeout, oldTime;
        bool oldMute, rewardEarned, rewardedRequest, opened;
        Action<bool> completion;
        int requestId;
        public bool testRewardInEditor = true;
        void Awake()
        {
            gameObject.name = "D78_Platform";
            nextInterstitial = Time.realtimeSinceStartup + 180;
        }
        void Start()
        {
#if D78_YG2
            YG.YG2.onGetSDKData += YGReady;
            if(YG.YG2.isSDKEnabled) YGReady();
#elif UNITY_WEBGL && !UNITY_EDITOR
            D78Init(gameObject.name);
#else
            Ready = true; Initialized?.Invoke();
#endif
        }
        public void OnSDKReady(string language) { Language = language; Ready = true; Initialized?.Invoke(); }
        public void MarkReady()
        {
#if D78_YG2
            YG.YG2.GameReadyAPI();
#elif UNITY_WEBGL && !UNITY_EDITOR
            D78Ready();
#endif
        }
        public void Gameplay(bool active)
        {
#if D78_YG2
            if(active) YG.YG2.GameplayStart(); else YG.YG2.GameplayStop();
#elif UNITY_WEBGL && !UNITY_EDITOR
            D78Gameplay(active ? 1 : 0);
#endif
        }
        public void Interstitial(Action continuation = null)
        {
            if (NoInterstitial || !Ready || Busy || Time.realtimeSinceStartup < nextInterstitial) { continuation?.Invoke(); return; }
#if D78_YG2
            if(!YG.YG2.isTimerAdvCompleted || YG.YG2.nowAdsShow){continuation?.Invoke();return;}
#endif
            nextInterstitial = Time.realtimeSinceStartup + 180;
            Request(false, _ => continuation?.Invoke());
        }
        public void Rewarded(Action<bool> callback)
        {
            if (!Ready || Busy) { callback?.Invoke(false); return; }
#if D78_YG2
            if(YG.YG2.nowAdsShow){callback?.Invoke(false);return;}
#endif
            Request(true, callback);
        }
        void Request(bool rewarded, Action<bool> callback)
        {
            requestId++;
            Busy = true; completion = callback; rewardEarned = false; rewardedRequest = rewarded; opened = false;
            timeout = Time.realtimeSinceStartup + 90;
            oldTime = Time.timeScale; oldMute = AudioListener.pause;
            Time.timeScale = 0; Gameplay(false); AudioListener.pause = true;
#if D78_YG2
            AttachYGAd();
            // YG2 owns its pause state. Restore ours before it opens.
            Time.timeScale=oldTime;AudioListener.pause=oldMute;
            if(rewarded) YG.YG2.RewardedAdvShow("d78_"+requestId); else YG.YG2.InterstitialAdvShow();
#elif UNITY_WEBGL && !UNITY_EDITOR
            D78Ad(rewarded ? 1 : 0, requestId);
#else
            if (rewarded && testRewardInEditor) { OnAdOpen(requestId.ToString()); OnReward(requestId.ToString()); }
            Finish();
#endif
        }
#if D78_YG2
        void YGReady(){if(Ready)return;OnSDKReady(
#if EnvirData_yg
            YG.YG2.envir.language
#else
            ""
#endif
            );}
        void AttachYGAd(){YG.YG2.onOpenAnyAdv+=YGOpen;YG.YG2.onCloseAnyAdv+=YGClose;YG.YG2.onErrorAnyAdv+=YGClose;YG.YG2.onRewardAdv+=YGReward;}
        void DetachYGAd(){YG.YG2.onOpenAnyAdv-=YGOpen;YG.YG2.onCloseAnyAdv-=YGClose;YG.YG2.onErrorAnyAdv-=YGClose;YG.YG2.onRewardAdv-=YGReward;}
        void YGOpen(){opened=true;}
        void YGClose(){Finish();}
        void YGReward(string id){if(Busy&&rewardedRequest&&id=="d78_"+requestId)rewardEarned=true;}
        void OnDestroy(){DetachYGAd();YG.YG2.onGetSDKData-=YGReady;}
#endif
        bool Matches(string id) => Busy && int.TryParse(id, out int parsed) && parsed == requestId;
        public void OnAdOpen(string id) { if (Matches(id)) opened = true; }
        public void OnReward(string id) { if (Matches(id) && rewardedRequest) rewardEarned = true; }
        public void OnAdClose(string id) { if (Matches(id)) Finish(); }
        void Update() { if (Busy && Time.realtimeSinceStartup > timeout) Finish(); }
        void Finish()
        {
            if (!Busy) return;
            Busy = false;
#if D78_YG2
            DetachYGAd();
#endif
            if (opened) nextInterstitial = Mathf.Max(nextInterstitial, Time.realtimeSinceStartup + (rewardedRequest ? 90 : 180));
            Time.timeScale = oldTime; AudioListener.pause = oldMute;
            var cb = completion; completion = null; cb?.Invoke(rewardedRequest && rewardEarned);
        }
    }
}
