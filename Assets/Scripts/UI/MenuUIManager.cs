using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Arc;
using Isometric.Data;
using Isometric.Cam;
using Isometric.Sound;
using Isometric.Environment;

namespace Isometric.UI
{
    public class MenuUIManager : UIPopupBase
    {
        [Serializable]
        private class PlayPlayDirectInfo
        {
            public List<Info> Infos;

            [Serializable]
            public class Info
            {
                public MapType MapType;
                public int LevelIndex;
            }
        }


        [SerializeField] Canvas m_Canvas;
        [SerializeField] GameObject m_Popup;
        [SerializeField] PlayDoTweenSequence m_OpeningSequence;
        [SerializeField] PlayDoTweenSequence m_ClosingSequence;
        [SerializeField] bool m_HideOnSetup;
        [SerializeField] bool m_HasDirectPlay;
        [NaughtyAttributes.ShowIf(nameof(m_HasDirectPlay))]
        [SerializeField] PlayPlayDirectInfo m_PlayDirectInfos;

        private bool m_IsOpen = false;
        

        [Header("---Uppper---")]
        [SerializeField] float m_UpperHideableUIValueY;
        [SerializeField] List<RectTransform> m_UpperHideableUI;

        [Header("---Right---")]
        [SerializeField] float m_RightHideableUIValueX;
        [SerializeField] List<RectTransform> m_RightHideableUI;

        [Header("---Left---")]
        [SerializeField] float m_LeftHideableUIValueX;
        [SerializeField] List<RectTransform> m_LeftHideableUI;

        [Header("---Lower---")]
        [SerializeField] float m_LowerHideableUIValueY;
        [SerializeField] List<RectTransform> m_LowerHideableUI;

        [Header("---Play Button---")]
        [SerializeField] TextMeshProUGUI m_PlayButtonText;
        [SerializeField] GameObject m_HardLevelIconObj;

        [Header("---Achievement Notification---")]
        [SerializeField] NotificationParentUI m_AchievementNotificationParent;

        [Header("---Vending Machien Button---")]
        [SerializeField] GameObject m_VendingMachineButton;
        [SerializeField] TextMeshProUGUI m_VendingMachineButtonText;

        [Header("---Daily Pruchase Offer Button---")]
        [SerializeField] GameObject m_DailyPurchaseOfferButton;

        [Header("---Daily Rewards Button---")]
        [SerializeField] GameObject m_DailyRewardsButton;

        [Header("---Limited Time Offer Button---")]
        [SerializeField] GameObject m_LimitedTimeOfferButton;

        [Header("---Starter Pack Offer Button---")]
        [SerializeField] GameObject m_StarterPackOfferButton;

        [Header("---No Ads Button---")]
        [SerializeField] bool m_DisableNoAdsButton;
        [SerializeField] GameObject m_NoAdsPurchaseButton;

        [Header("---Profile Button---")]
        [SerializeField] Image m_ProfileButtonBackgroundImage;
        [SerializeField] Image m_ProfileButtonAvtarImage;
        [SerializeField] Image m_ProfileButtonFrameImage;


        private void OnEnable()
        {
            if (!m_DisableNoAdsButton)
            {
                GlobalEventHolder.OnNoAdsPurchaseSuccessful += OnNoAdsPurchaseSuccessful;
            }
        }

        private void OnDisable()
        {
            if (!m_DisableNoAdsButton)
            {
                GlobalEventHolder.OnNoAdsPurchaseSuccessful -= OnNoAdsPurchaseSuccessful;
            }
        }

        public override void Setup()
        {
            if (m_HideOnSetup)
            {
                foreach (var upperHideableUI in m_UpperHideableUI)
                {
                    Vector2 position = upperHideableUI.anchoredPosition;
                    position.y = m_UpperHideableUIValueY;

                    upperHideableUI.anchoredPosition = position;
                }

                foreach (var rightHideableUI in m_RightHideableUI)
                {
                    Vector2 position = rightHideableUI.anchoredPosition;
                    position.x = m_RightHideableUIValueX;

                    rightHideableUI.anchoredPosition = position;
                }

                foreach (var leftHideableUI in m_LeftHideableUI)
                {
                    Vector2 position = leftHideableUI.anchoredPosition;
                    position.x = m_LeftHideableUIValueX;

                    leftHideableUI.anchoredPosition = position;
                }

                foreach (var lowerHideableUI in m_LowerHideableUI)
                {

                    Vector2 position = lowerHideableUI.anchoredPosition;
                    position.y = m_LowerHideableUIValueY;

                    lowerHideableUI.anchoredPosition = position;
                }

                DataLevel currentDataLevel = DataManager.GetCurrentDataLevel();
                if (currentDataLevel == null)
                {
                    m_PlayButtonText.text = (DataManager.CurrentMapLevelIndex).ToString();
                }
                else
                {
                    m_PlayButtonText.text = (DataManager.CurrentMapLevelIndex + 1).ToString();
                    if(currentDataLevel.LevelDifficultyType == LevelDifficulty.Hard)
                    {
                        m_HardLevelIconObj.SetActive(true);
                    }
                    else
                    {
                        m_HardLevelIconObj.SetActive(false);
                    }
                }

                m_IsOpen = false;
            }
            else
            {
                m_IsOpen = true;

                DataLevel currentDataLevel = DataManager.GetCurrentDataLevel();
                if (currentDataLevel == null)
                {
                    m_PlayButtonText.text = (DataManager.CurrentMapLevelIndex).ToString();
                }
                else
                {
                    m_PlayButtonText.text = (DataManager.CurrentMapLevelIndex + 1).ToString();
                    if(currentDataLevel.LevelDifficultyType == LevelDifficulty.Hard)
                    {
                        m_HardLevelIconObj.SetActive(true);
                    }
                    else
                    {
                        m_HardLevelIconObj.SetActive(false);
                    }
                }
            }

            SetupNoAdsPurchaseButton();
            SetupVendingMachineButton();
            SetupDailyRewardsButton();
            SetupDailyPurchaseOfferButton();
            SetupLimtiedTimeOfferButton();
            SetupStarterPackOfferButton();
        }

        public override void OpenPopup(Action onCompete)
        {
            if (m_IsOpen == false)
            {
                m_IsOpen = true;
                m_Popup.SetActive(true);
                m_OpeningSequence.PlaySequence(onCompete);
            }
            else
            {
                onCompete?.Invoke();
            }
        }

        public override void ClosePopup(Action onComplete)
        {
            if (m_IsOpen == true)
            {
                m_IsOpen = false;
                m_ClosingSequence.PlaySequence(() => {
                    onComplete?.Invoke();
                    m_Popup.SetActive(false);
                });
            }
            else
            {
                onComplete?.Invoke();
            }

        }

        public void OnPlayButton()
        {
            if (m_HasDirectPlay)
            {
                MapType currentMapType = DataManager.CurrentMapType;
                int levelIndex = DataManager.CurrentMapLevelIndex;
                DataLevel currentLevel = DataManager.GetCurrentDataLevel();
                var directPlayInfo = m_PlayDirectInfos.Infos.Find((x) => x.MapType == currentMapType && x.LevelIndex == levelIndex);
                if (directPlayInfo != null && currentLevel != null)
                {
                    if (HeartTimeCurrencyCounter.HasHeartTimeCurrency() || DataManager.HeartCurrency > 0)
                    {
                        HeartCurrencyUIController.SetValueForShouldBeMinusOne(true);

                        UIManager.UIInteractionOff();
                        CameraController.Interactability(false);
                        ClosePopup(() =>
                        {
                            LoadingUIManager.ShowLoadingScreen(() =>
                            {
                                EnvironmentItemsDisabler.DisableItemsForGameplay();
                                CameraController.SetupForGameplay(null);
                                SoundManager.StopFadeOut(SoundType.MenuMusic1, 0.3f, false);
                            }, () =>
                            {
                                UIManager.UIInteractionOn();
                                UIManager.SetupForGameplay();
                                SoundManager.PlaySoundFadeIn(SoundType.GameMusic1, 0.3f, true, false);
                            });
                        });
                        /* CameraController.SetupForGameplay(() =>
                        {
                            ClosePopup(() =>
                            {

                                UIManager.UIInteractionOn();
                                UIManager.SetupForGameplay();
                            });
                        }); */
                        return;
                    }
                    else
                    {
                        GeneralPopupUIManager.OpenNoMoreHeartPopup();
                        return;
                    }
                }
            }

            UIManager.UIInteractionOff();
            ClosePopup(() =>
            {
                LoadingUIManager.ShowLoadingScreen(() =>
                {
                    EnvironmentItemsDisabler.DisableItemsForGameplay();
                    CameraController.SetEnvironemntInteractiblity(false);
                    CameraController.Interactability(false);
                    CameraController.SetupForGameplay(null);
                    SoundManager.StopFadeOut(SoundType.MenuMusic1, 0.3f, false);
                }, () =>
                {
                    UIManager.OpenUpgradePopup();
                    SoundManager.PlaySoundFadeIn(SoundType.GameMusic1, 0.3f, true, false);
                });
            });
        }

        #region Daily Purchase Offer
        private void SetupDailyPurchaseOfferButton()
        {
            DailyPurchaseOfferUIManager dailyPurchaseOffer = UIManager.GetPopup<DailyPurchaseOfferUIManager>();
            if(dailyPurchaseOffer != null)
            {
                dailyPurchaseOffer.InsertPurchaseButton(m_DailyPurchaseOfferButton);
            }
            else
            {
                Debug.LogWarning(typeof(DailyPurchaseOfferUIManager) + " is null");
            }
        }

        public void OnDailyPurchaseOfferButton()
        {
            UIManager.OpenPopup<DailyPurchaseOfferUIManager>(true, true);
        }
        #endregion

        #region Daily Rewards
        public void SetupDailyRewardsButton()
        {
            DailyRewardUIManager dailyRewardUIManager = UIManager.GetPopup<DailyRewardUIManager>();
            if (dailyRewardUIManager != null)
            {
                if (dailyRewardUIManager.IsPopupEnabled())
                {
                    m_DailyRewardsButton.SetActive(true);
                }
                else
                {
                    m_DailyRewardsButton.SetActive(false);
                }
            }
            else
            {
                Debug.LogWarning(typeof(DailyRewardUIManager) + " is null");
            }
        }

        public void OnDailyRewardButton()
        {
            UIManager.OpenPopup<DailyRewardUIManager>(true, true);
        }
        #endregion

        #region Limtied Time Offer
        private void SetupLimtiedTimeOfferButton()
        {
            LimitedTimeOfferUIManager limitedTimeOffer = UIManager.GetPopup<LimitedTimeOfferUIManager>();
            if(limitedTimeOffer != null)
            {
                limitedTimeOffer.InsertPurchaseButton(m_LimitedTimeOfferButton);
            }
            else
            {
                Debug.LogWarning(typeof(LimitedTimeOfferUIManager) + " is null");
            }
        }

        public void OnLimitedTimeOfferButton()
        {
            UIManager.OpenPopup<LimitedTimeOfferUIManager>(true, true);
        }
        #endregion

        #region Starter Pack Offer
        private void SetupStarterPackOfferButton()
        {
            StarterPackOfferUIManager starterPackOffer = UIManager.GetPopup<StarterPackOfferUIManager>();
            if(starterPackOffer != null)
            {
                starterPackOffer.InsertPurchaseButton(m_StarterPackOfferButton);
            }
            else
            {
                Debug.LogWarning(typeof(StarterPackOfferUIManager) + " is null");
            }
        }

        public void OnStarterPackOfferButton()
        {
            UIManager.OpenPopup<StarterPackOfferUIManager>(true, true);
        }
        #endregion

        #region No Ads Button
        private void SetupNoAdsPurchaseButton()
        {
            if (!m_DisableNoAdsButton)
            {
                if (DataManager.NoAdsPurchase == false
                    && AdsController.ShouldEnableNoAdsPurchaseButton())
                {
                    m_NoAdsPurchaseButton.SetActive(true);
                }
                else
                {
                    m_NoAdsPurchaseButton.SetActive(false);
                }
            }
            else
            {
                m_NoAdsPurchaseButton.SetActive(false);
            }
        }

        public void OnNoAdsPurchaseButton()
        {
            UIManager.OpenPopup<NoAdsUIManager>(false, true);
        }

        private void OnNoAdsPurchaseSuccessful()
        {
            m_NoAdsPurchaseButton.SetActive(false);
        }

        public void ShowNoAdsPurchaseButton()
        {
            if (DataManager.NoAdsPurchase == false)
            {
                m_NoAdsPurchaseButton.SetActive(true);
            }
            else
            {
                m_NoAdsPurchaseButton.SetActive(false);
            }
        }
        #endregion

        #region Vending Machine
        private void SetupVendingMachineButton()
        {
            VendingMachineUIManager vendingMachine = UIManager.GetPopup<VendingMachineUIManager>();
            if (vendingMachine != null)
            {
                vendingMachine.InsertVendingMachineButton(m_VendingMachineButton, m_VendingMachineButtonText);
            }
            else
            {
                Debug.LogWarning(typeof(VendingMachineUIManager) + " is null");
            }
        }

        public void OnVendingMachineButton()
        {
            UIManager.OpenPopup<VendingMachineUIManager>(true, true);
        }
        #endregion

        public void OnSettingButton()
        {
            UIManager.OpenPopup<SettingUIManager>(false, true);
        }

        public void OnAchievementButton()
        {
            UIManager.OpenPopup<AchievementUIManager>(true, true);
        }

        public NotificationParentUI GetAchievementButtonNotificationParent()
        {
            return m_AchievementNotificationParent;
        }

        public void OnStarItemButton()
        {
            UIManager.OpenPopup<StarItemUnlockingUIManager>(true, true);
        }

        /// <summary>
        /// Returns BackgroundImage, AvtarImage, FrameImage
        /// </summary>
        public Tuple<Image, Image, Image> GetProfileButtonRelatedImages()
        {
            return new Tuple<Image, Image, Image>(m_ProfileButtonBackgroundImage, m_ProfileButtonAvtarImage, m_ProfileButtonFrameImage);
        }

        public void OnProfileButton()
        {
            UIManager.OpenPopup<ProfileUIManager>(true, true);
        }

        public void OnMapButton()
        {
            UIManager.OpenPopup<MapUIManager>(false, true);
        }
    }
}
