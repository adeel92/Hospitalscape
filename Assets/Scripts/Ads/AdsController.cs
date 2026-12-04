using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using TMPro;
using NaughtyAttributes;
using Isometric.Data;
using Isometric.UI;
using Arc;

namespace Isometric
{
    public class AdsController : MonoBehaviour
    {
        private static AdsController s_Instance;

        private static bool s_HasJustSeenRewardedAd = false;
        private static bool s_IsFirstTime = true;
        //  private static bool s_IsFirstYSOEmptyCall = false;
        private static bool s_CanShowInterstitialAd = false;
        private static int s_TryingToShowAtTheEndOfLevelIndex = -1;

        private const string c_Ads_FirstNoAdPopupShownKey = "Ads_FirstNoAdPopupShownKey";
        private const string c_Ads_NoAdPopupShowAgainAndAgainKey = "Ads_NoAdPopupShowAgainAndAgainKey ";
        private const string c_Ads_RewardAdsCounting = "Ads_FinalPopupRewardAdsCounting ";
        private static int s_PerLevelInterstitialShowCount = 0;

        [Header("---Interstitial---")]
        [SerializeField] int m_ShowInterstitialAfterAndAtLevel = 1;
        [Header("-This will override the " + nameof(m_ShowInterstitialAfterAndAtLevel))]
        [SerializeField] List<int> m_ShowInterstitialAtLevelIndex;

        [Header("---Reward---")]
        [SerializeField] bool m_EnableRewardThirdLogic;
        [SerializeField] int m_DisableFinalPopupRewardButtonTillLevelInclusive;
        [SerializeField] int m_CountRewardAdsLevelMinRangeInclusive;
        [SerializeField] int m_CountRewardAdsLevelMaxRangeInclusive;
        [SerializeField] int m_NumberOfRewardedAdsToBeCounted;
        [SerializeField, ReadOnly] int m_NumberOfRewardCount;

        private void Awake()
        {
            if (s_Instance == null)
            {
                s_Instance = this;
            }
        }

        public static void Setup()
        {
            if (s_Instance == null)
            {
                PrintNullInstanceError();
                return;
            }

            int levelIndex = DataManager.CurrentMapLevelIndex;
            if ((levelIndex + 1) > s_Instance.m_ShowInterstitialAfterAndAtLevel &&
                DataManager.GetBool(c_Ads_FirstNoAdPopupShownKey, false) == false)
            {
                DataManager.SetBool(c_Ads_FirstNoAdPopupShownKey, true);
                DataManager.SaveData();
                MenuUIManager menuUIManager = UIManager.GetPopup<MenuUIManager>();
                if(menuUIManager != null)
                {
                    menuUIManager.ShowNoAdsPurchaseButton();
                }
            }

            s_Instance.m_NumberOfRewardCount = DataManager.GetInt(c_Ads_RewardAdsCounting, 0);

            // if(!s_IsFirstYSOEmptyCall)
            // {
            //     if(!DataManager.NoAdsPurchase)
            //     {
            //         Debug.Log("FIRST YSO EMPTY CALL");
            //         YsoCorp.GameUtils.YCManager.instance.adsManager.ShowInterstitial();
            //     }
            //     s_IsFirstYSOEmptyCall = true;
            // }
        }

        public static void CheckNoAdsPurchase()
        {
            if(s_Instance == null)
            {
                PrintNullInstanceError();
                return;
            }

            if (InAppManagerV5.HasAlreadyPurchased(PurchasingPackageType.NoAdsPack))
            {
                DataManager.NoAdsPurchase = true;
                DataManager.SaveData();
                PlayerPrefs.SetInt("RemoveAds", 1);
            }
        }

        public static void ShowInterstitialAd()
        {
            if (s_Instance == null)
            {
                PrintNullInstanceError();
                return;
            }

            if (s_IsFirstTime)
            {
                s_IsFirstTime = false;
                return;
            }

            if (s_CanShowInterstitialAd == false)
            {
                return;
            }

            s_Instance.m_NumberOfRewardCount = DataManager.GetInt(c_Ads_RewardAdsCounting, 0);
            if (s_Instance.m_EnableRewardThirdLogic && DataManager.GetInt(c_Ads_RewardAdsCounting, 0) >= s_Instance.m_NumberOfRewardedAdsToBeCounted)
            {
                s_Instance.ShowInterstitialAdInEveryThirdLevel();
            }
            else if(s_Instance.ShowInterstitialAtTargetedLevel()){}
            else
            {
                s_Instance.ShowInterstitialAdDireclty();
            }
        }

        private bool ShowInterstitialAtTargetedLevel()
        {
            if (s_HasJustSeenRewardedAd)
            {
                return false;
            }

            if(!s_Instance.m_ShowInterstitialAtLevelIndex.Contains(s_TryingToShowAtTheEndOfLevelIndex))
            {
                return false;
            }

            Debug.Log("----------Ad Shown");
            AdManager.ShowInterstitial(ShowNoAdsPoupp, null);
            // if(!DataManager.NoAdsPurchase)
            // {
                
            //     if(YsoCorp.GameUtils.YCManager.instance.adsManager.ShowInterstitial())
            //     {
            //         ShowNoAdsPoupp();
            //         int level = DataManager.CurrentMapLevelIndex + 1;
            //         GameFirebaseManager.LogEvent("Level_" + level + "_", FirebaseLogType.InterstitialAdCall);
            //     }
            // }

            return true;
        }

        private void ShowInterstitialAdDireclty()
        {
            int levelIndex = DataManager.CurrentMapLevelIndex;
            if (levelIndex < s_Instance.m_ShowInterstitialAfterAndAtLevel - 1)
            {
                return;
            }

            if (s_HasJustSeenRewardedAd)
            {
                s_HasJustSeenRewardedAd = false;
                return;
            }

            Debug.Log("----------Ad Shown");

            AdManager.ShowInterstitial(ShowNoAdsPoupp, null);
            // if(!DataManager.NoAdsPurchase)
            // {
            //     if(YsoCorp.GameUtils.YCManager.instance.adsManager.ShowInterstitial())
            //     {
            //         ShowNoAdsPoupp();
            //         int level = DataManager.CurrentMapLevelIndex + 1;
            //         GameFirebaseManager.LogEvent("Level_" + level + "_", FirebaseLogType.InterstitialAdCall);
            //     }
            // }
        }

        private void ShowInterstitialAdInEveryThirdLevel()
        {

            int levelIndex = DataManager.CurrentMapLevelIndex;
            if (!(levelIndex > s_Instance.m_ShowInterstitialAfterAndAtLevel && (levelIndex - (s_Instance.m_ShowInterstitialAfterAndAtLevel) + 1) % 3 == 0))
            {
                if (levelIndex - (s_Instance.m_ShowInterstitialAfterAndAtLevel - 1) != 0)
                {
                    s_PerLevelInterstitialShowCount = 0;
                    return;
                }
            }

            if (s_HasJustSeenRewardedAd)
            {
                s_HasJustSeenRewardedAd = false;
                s_PerLevelInterstitialShowCount--;
                return;
            }

            if (s_PerLevelInterstitialShowCount != 0)
            {
                s_PerLevelInterstitialShowCount--;
                return;
            }
            else
            {
                s_PerLevelInterstitialShowCount = 2;
            }

            Debug.Log("----------Ad Shown");

            AdManager.ShowInterstitial(ShowNoAdsPoupp, null);
            // if(!DataManager.NoAdsPurchase)
            // {
            //     if(YsoCorp.GameUtils.YCManager.instance.adsManager.ShowInterstitial())
            //     {
            //         ShowNoAdsPoupp();
            //         int level = DataManager.CurrentMapLevelIndex + 1;
            //         GameFirebaseManager.LogEvent("Level_" + level + "_", FirebaseLogType.InterstitialAdCall);
            //     }
            // }
        }

        void ShowNoAdsPoupp()
        {
            if (DataManager.GetBool(c_Ads_FirstNoAdPopupShownKey, false) == false)
            {
                UIManager.OpenPopup<NoAdsUIManager>(false, true);
                MenuUIManager menuUIManager = UIManager.GetPopup<MenuUIManager>();
                if (menuUIManager != null)
                {
                    menuUIManager.ShowNoAdsPurchaseButton();
                }

                DataManager.SetBool(c_Ads_FirstNoAdPopupShownKey, true);
                DataManager.SaveData();
            }
            else if (DataManager.GetInt(c_Ads_NoAdPopupShowAgainAndAgainKey, 0) >= 3)
            {
                UIManager.OpenPopup<NoAdsUIManager>(false, true);
                DataManager.SetInt(c_Ads_NoAdPopupShowAgainAndAgainKey, 0);
                DataManager.SaveData();
            }
            else
            {
                DataManager.SetInt(c_Ads_NoAdPopupShowAgainAndAgainKey, DataManager.GetInt(c_Ads_NoAdPopupShowAgainAndAgainKey, 0) + 1);
                DataManager.SaveData();
            }
        }

        public static void SetShouldShowInterstitialAd(bool value, int tryingToShowAtTheEndOfLevelIndex )
        {
            s_CanShowInterstitialAd = value;
            s_TryingToShowAtTheEndOfLevelIndex = tryingToShowAtTheEndOfLevelIndex;
        }

        public static void SetSeenRewardedAd(bool value)
        {
            s_HasJustSeenRewardedAd = value;
        }

        public static bool ShouldNoAdsPopupBeEnabled()
        {
            if (s_Instance == null)
            {
                PrintNullInstanceError();
                return false;
            }

            int levelIndex = DataManager.CurrentMapLevelIndex;
            if ((levelIndex + 1) >= s_Instance.m_ShowInterstitialAfterAndAtLevel)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public static bool ShouldEnableNoAdsPurchaseButton()
        {
            if (s_Instance == null)
            {
                PrintNullInstanceError();
                return false;
            }

            int levelIndex = DataManager.CurrentMapLevelIndex;
            if ((levelIndex + 1) >= s_Instance.m_ShowInterstitialAfterAndAtLevel)
            {
                if (DataManager.GetBool(c_Ads_FirstNoAdPopupShownKey, false))
                {
                    return true;
                }
                else
                {
                    return false;
                }
                //return true;

            }
            else
            {
                return false;
            }
        }

        public static bool DisableFinalPopupScreenRewardButtons()
        {
            if (s_Instance == null)
            {
                PrintNullInstanceError();
                return false;
            }

            int level = DataManager.CurrentMapLevelIndex + 1;

            if (level > s_Instance.m_DisableFinalPopupRewardButtonTillLevelInclusive)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        public static void CountFinalPopupRewardAds()
        {
            if (s_Instance == null)
            {
                PrintNullInstanceError();
                return;
            }

            int level = DataManager.CurrentMapLevelIndex + 1;
            if (level >= s_Instance.m_CountRewardAdsLevelMinRangeInclusive
                && level <= s_Instance.m_CountRewardAdsLevelMaxRangeInclusive)
            {
                int count = DataManager.GetInt(c_Ads_RewardAdsCounting, 0);
                count++;
                DataManager.SetInt(c_Ads_RewardAdsCounting, count);
                DataManager.SaveData();
                s_Instance.m_NumberOfRewardCount = count;
            }
        }

        public void ShowInterstitialAdForTest()
        {
            //YsoCorp.GameUtils.YCManager.instance.adsManager.ShowInterstitial();
            AdManager.ShowInterstitial(null, null);
        }

        public void ShowRewardAdForTest()
        {
            AdManager.ShowRewardedVideo(null, null, null);
            //YsoCorp.GameUtils.YCManager.instance.adsManager.ShowRewarded(null);
        }

        private static void PrintNullInstanceError()
        {
            Debug.LogWarning("Instance of " + nameof(AdsController) + " is null");
        }
    }
}
