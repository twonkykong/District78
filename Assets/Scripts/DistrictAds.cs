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
#if UNITY_WEBGL && !UNITY_EDITOR
            D78Init(gameObject.name);
#else
            Ready = true; Initialized?.Invoke();
#endif
        }
        public void OnSDKReady(string language) { Language = language; Ready = true; Initialized?.Invoke(); }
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
        public void Interstitial(Action continuation = null)
        {
            if (NoInterstitial || !Ready || Busy || Time.realtimeSinceStartup < nextInterstitial) { continuation?.Invoke(); return; }
            nextInterstitial = Time.realtimeSinceStartup + 180;
            Request(false, _ => continuation?.Invoke());
        }
        public void Rewarded(Action<bool> callback)
        {
            if (!Ready || Busy) { callback?.Invoke(false); return; }
            Request(true, callback);
        }
        void Request(bool rewarded, Action<bool> callback)
        {
            requestId++;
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
        public void OnAdOpen(string id) { if (Matches(id)) opened = true; }
        public void OnReward(string id) { if (Matches(id) && rewardedRequest) rewardEarned = true; }
        public void OnAdClose(string id) { if (Matches(id)) Finish(); }
        void Update() { if (Busy && Time.realtimeSinceStartup > timeout) Finish(); }
        void Finish()
        {
            if (!Busy) return;
            Busy = false;
            if (opened) nextInterstitial = Mathf.Max(nextInterstitial, Time.realtimeSinceStartup + (rewardedRequest ? 90 : 180));
            Time.timeScale = oldTime; AudioListener.pause = oldMute;
            var cb = completion; completion = null; cb?.Invoke(rewardedRequest && rewardEarned);
        }
    }
}
