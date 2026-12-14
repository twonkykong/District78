using System;
using System.Runtime.CompilerServices;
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
        public string LastStatus {get;private set;} = "Not initialized";
        public string Provider {get;private set;} = "unknown";
        string placement;
        public void OnPlatformStatus(string status){LastStatus=status;Debug.Log("[D78 SDK] "+status);}
        public void OnPlatformProvider(string provider){Provider=provider;Debug.Log("[D78 SDK] provider="+provider);}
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
            Debug.Log("[D78 ADS] Awake; first fullscreen eligible after 180s");
        }
        void Start()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            Debug.Log("[D78 SDK] Initializing native WebGL bridge");D78Init(gameObject.name);
#else
            Provider="editor simulation";OnPlatformStatus("Editor simulation; real ads require portal draft");Ready = true; Initialized?.Invoke();
#endif
        }
        public void OnSDKReady(string language) { Language = language; Ready = true;Debug.Log("[D78 SDK] initialization callback lang="+language+" provider="+Provider); Initialized?.Invoke(); }
        public void MarkReady()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            D78Ready();
#endif
        }
        public void Gameplay(bool active)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            D78Gameplay(active ? 1 : 0);
#endif
        }
        public void Interstitial(Action continuation = null, [CallerMemberName] string source="")
        {
            float left=Mathf.Max(0,nextInterstitial-Time.realtimeSinceStartup);Debug.Log($"[D78 ADS] Interstitial placement={source} ready={Ready} busy={Busy} cooldown={left:F1}s disabled={NoInterstitial} provider={Provider}");
            if (NoInterstitial || !Ready || Busy || left>0) { OnPlatformStatus("Interstitial skipped: "+(NoInterstitial?"disabled":!Ready?"SDK not ready":Busy?"busy":"cooldown "+left.ToString("F1")+"s"));continuation?.Invoke(); return; }
            placement=source;
            nextInterstitial = Time.realtimeSinceStartup + 180;
            Request(false, _ => continuation?.Invoke());
        }
        public void Rewarded(Action<bool> callback, [CallerMemberName] string source="")
        {
            Debug.Log($"[D78 ADS] Rewarded placement={source} ready={Ready} busy={Busy} provider={Provider}");if (!Ready || Busy) { OnPlatformStatus(!Ready?"Rewarded skipped: SDK not ready":"Rewarded skipped: busy");callback?.Invoke(false); return; }
            placement=source;
            Request(true, callback);
        }
        void Request(bool rewarded, Action<bool> callback)
        {
            requestId++;Debug.Log($"[D78 ADS] request #{requestId} rewarded={rewarded} placement={placement}");
            Busy = true; completion = callback; rewardEarned = false; rewardedRequest = rewarded; opened = false;
            timeout = Time.realtimeSinceStartup + 90;
            oldTime = Time.timeScale; oldMute = AudioListener.pause;
            Time.timeScale = 0; Gameplay(false); AudioListener.pause = true;
#if UNITY_WEBGL && !UNITY_EDITOR
            D78Ad(rewarded ? 1 : 0, requestId);
#else
            if (rewarded && testRewardInEditor) { OnAdOpen(requestId.ToString()); OnReward(requestId.ToString()); }
            Finish();
#endif
        }
        bool Matches(string id) => Busy && int.TryParse(id, out int parsed) && parsed == requestId;
        public void OnAdOpen(string id) { Debug.Log("[D78 ADS] onOpen #"+id);if (Matches(id)) opened = true; }
        public void OnReward(string id) { Debug.Log("[D78 ADS] onRewarded #"+id);if (Matches(id) && rewardedRequest) rewardEarned = true; }
        public void OnAdClose(string id) { Debug.Log("[D78 ADS] onClose #"+id);if (Matches(id)) Finish(); }
        void Update() { if (Busy && Time.realtimeSinceStartup > timeout){OnPlatformStatus("Ad callback timeout #"+requestId);Finish();} }
        void Finish()
        {
            if (!Busy) return;
            Debug.Log($"[D78 ADS] finish #{requestId} placement={placement} opened={opened} rewardGranted={rewardedRequest&&rewardEarned}");Busy = false;
            if (opened) nextInterstitial = Mathf.Max(nextInterstitial, Time.realtimeSinceStartup + (rewardedRequest ? 90 : 180));
            Time.timeScale = oldTime; AudioListener.pause = oldMute;
            var cb = completion; completion = null; cb?.Invoke(rewardedRequest && rewardEarned);
        }
    }
}
