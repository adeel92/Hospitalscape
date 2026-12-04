using System;
using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;

namespace Isometric
{
    public class GameFirebaseManager : MonoBehaviour
    {
        private static GameFirebaseManager Instance;
        [SerializeField] bool m_EnableLogging = true;
        [Space, SerializeField] List<FirebaseLogInfo> logsInfo;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(this.gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public static void LogEvent(string firstConcateString, FirebaseLogType logType)
        {
            if (Instance != null)
            {
                if (!Instance.m_EnableLogging)
                {
                    Debug.LogWarning("Logging is disabled");
                    return;
                }

                var logInfo = Instance.logsInfo.Find((x) => x.Type == logType);
                if (logInfo != null)
                {
                    // FirebaseManager.LogEvent(firstConcateString + logInfo.Log);
                }
                else
                {
                    Debug.LogWarning("Log not found");
                }
            }
            else
            {
                Debug.Log("Firebase Manager Instance is null");
            }
        }

        public static void LogEvent(string firstConcateString, FirebaseLogType logType, string lastConcateString)
        {
            if (Instance != null)
            {
                if (!Instance.m_EnableLogging)
                {
                    Debug.LogWarning("Logging is disabled");
                    return;
                }
                
                var logInfo = Instance.logsInfo.Find((x) => x.Type == logType);
                if (logInfo != null)
                {
                    // FirebaseManager.LogEvent(firstConcateString + logInfo.Log + lastConcateString);
                }
                else
                {
                    Debug.LogWarning("Log not found");
                }
            }
            else
            {
                Debug.Log("Firebase Manager Instance is null");
            }
        }

        #region Editor
        #if UNITY_EDITOR
        [ContextMenu("Update Firebase Logs")]
        public void UpdateFirebaseLogs()
        {
            logsInfo = new List<FirebaseLogInfo>();

            foreach (FirebaseLogType type in Enum.GetValues(typeof(FirebaseLogType)))
            {
                string log = System.Text.RegularExpressions.Regex.Replace(
                    type.ToString(),
                    @"(?<!^)(?=[A-Z])",
                    "_"
                );

                logsInfo.Add(new FirebaseLogInfo
                {
                    Type = type,
                    Log = log
                });
            }

            EditorUtility.SetDirty(this);
        }
        #endif
        #endregion
    }


    [Serializable]
    public class FirebaseLogInfo
    {
        public FirebaseLogType Type;
        public string Log;
    }

    public enum FirebaseLogType
    {
        LevelStart,
        LevelWon,
        LevelLost,
        LevelLeft,
        LostVideoReward,
        WonVideoReward,
        HeartRefillVideoReward,
        UpgradeNurse,
        UpgradeBedCapacity,
        UpgradeDoctor,
        UpgradeStation,
        ShopOpen,
        ShopClose,
        ShopPack,
        AchievementPopupOpen,
        AchievementPopupClose,
        AchievementRewardCollection,
        AchievementCustomerRewardCollection,
        ProfilePopupOpen,
        ProfilePopupClose,
        ProfileAvatarPurchase,
        ProfileFramePurchase,
        VendingMachinePopupOpen,
        VendingMachinePopupClose,
        VendingMachineCollection,
        MapPopupOpen,
        MapPopupClose,
        UpgradePatience,
        ReviewRating,
        UpgradePopupSpeicalCoinOfferPurchased,
        RevivalOfferPurchased,
        NoAdOfferPopupOpen,
        NoAdOfferPopupClose,
        NoAdOfferPurchased,
        DailyRewardPopupOpen,
        DailyRewardPopupClose,
        DailyPurchaseOfferPopupOpen,
        DailyPurchaseOfferPopupClose,
        DailyPurchaseOfferPurchased,
        StaterOfferPopupOpen,
        StaterOfferPopupClose,
        StaterOfferPurchased,
        LimitedTimeOfferPopupOpen,
        LimitedTimeOfferPopupClose,
        LimitedTimeOfferPurchased,
        AppOpen,
        InterstitialAdCall,
        RewardedAdCall,
        GreatOffer,
        LevelRestart,
    }
}