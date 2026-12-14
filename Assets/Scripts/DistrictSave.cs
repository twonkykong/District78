using System;
using UnityEngine;

namespace District78
{
    [Serializable]
    public sealed class DistrictSave
    {
        public int version = 1, money = 50, strength = 10, stamina = 10, reputation, xp, wins, training, gym, story, outfit;
        public float energy = 100, music = .45f, effects = .8f;
        public string language = "";
        public bool claimedDaily;
        public string dailyDate = "";
        public long lastSeen;
        public int[] questState, questProgress;
        public int crew, crewTrust, clubTrust, neighborhoodTrust, storyTracked=-1, conflictChoice;
        public int races, memoryWins, dominoWins, reactionWins, collections, contracts, bestRaceMs;
        public int dailyContractMask;
        public string contractDate="";
        public int clubStations,clubStaff,clubMarketing,clubCash,clubVisits,clubTier,clubLifetime;
        public int furnitureMask,ownedClothes=1,ownedHair=1,clothesStyle,hairStyle;
        public int deliveryCount;
        public bool appearanceMigrated,homeVisited,homeExpanded,clubFloor2;
        public int courierTarget,courierRuns,speedTraining;
        public int albumMask,albumRewards;
        public long lastCoinAd;
        public bool bikeOwned,entranceParcel,entranceLetter,entranceAtticFound;
        public int dailyStreak;
        public string cacheDate="",dailyAdDate="";
        public bool noInterstitial;
        public string[] processedPurchases;
        public int Level => 1 + xp / 100;
        public static DistrictSave Load()
        {
            try
            {
                string json=PlayerPrefs.GetString("district78.v1","{}");
                #if D78_YG2_SAFE_PAY && YandexGamesPlatform_yg && Payments_yg && Storage_yg && Authorization_yg
                if(YG.YG2.isSDKEnabled&&!string.IsNullOrEmpty(YG.YG2.saves.district78Json))json=YG.YG2.saves.district78Json;
#endif
                var value = JsonUtility.FromJson<DistrictSave>(json);
                if (value != null && value.version == 1 && value.strength >= 10) return value;
            }
            catch (Exception e) { Debug.LogWarning(e.Message); }
            return new DistrictSave();
        }
        public void StoreLocal()
        {
            lastSeen = DateTime.UtcNow.Ticks;
            PlayerPrefs.SetString("district78.v1", JsonUtility.ToJson(this));
            PlayerPrefs.Save();
        }
        public void Store(){StoreLocal();
#if D78_YG2_SAFE_PAY && YandexGamesPlatform_yg && Payments_yg && Storage_yg && Authorization_yg
            if(YG.YG2.isSDKEnabled){YG.YG2.saves.district78Json=JsonUtility.ToJson(this);YG.YG2.SaveProgress();}
#endif
        }
    }
}
