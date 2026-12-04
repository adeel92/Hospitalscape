using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using TMPro;
using NaughtyAttributes;
using Arc;
using Isometric.Sound;
using Isometric.Data;

namespace Isometric.UI
{
    public class LimitedTimeOfferUIManager : UIPopupBase, IUIPopupOpenAsNextUpdatable
    {
        private const string c_ActiveTimeStampKey = "LTO_LimitedTimeOfferActiveTimeStampKey";
        private const string c_InactiveTimeStampKey = "LTO_LimitedTimeOfferInactiveTimeStampKey";

        [Serializable]
        private class LimitedTimeOffer
        {
            public PurchasingPackageType PackageType;
            public int CoinCount;
            public int GemCount;
            public int TimeFrozeBoosterCount;
            public int WaitressSpeedBoosterCount;
            public int InstanceOrderFillBoosterCount;
        }

        [Header("---Setup---")]
        [SerializeField] GameObject m_Popup;
        [SerializeField] PlayDoTweenSequence m_OpeningSequence;
        [SerializeField] PlayDoTweenSequence m_ClosingSequence;
        [SerializeField] TextMeshProUGUI m_CoinCountText;
        [SerializeField] TextMeshProUGUI m_GemCountText;
        [SerializeField] TextMeshProUGUI m_TimeFrozeBoosterCountText;
        [SerializeField] TextMeshProUGUI m_WaitressSpeedBoosterCountText;
        [SerializeField] TextMeshProUGUI m_InstanceOrderFillBoosterCountText;
        [SerializeField] TextMeshProUGUI m_PurchaseButtonText;
        [SerializeField] TextMeshProUGUI m_TimerText;

        [Header("---Parameters---")]
        [SerializeField] int m_EnableAfterAndAtLevel;
        [SerializeField] int m_OfferActiveTimeInSeconds;
        [SerializeField] int m_OfferInactiveTimeInSeconds;


        [SerializeField, ReadOnly] GameObject m_LimitedTimeOfferButton;
        [SerializeField] List<LimitedTimeOffer> m_LimitedTimeOffers;

        private LimitedTimeOffer m_CurrentLimitedTimeOffer = null;

        private DateTime m_ActivationDateTime;

        static bool s_HasShownInQueueInThisSession = false;
        bool m_IsEnabled = false;
        bool m_ShowAsUpdatable = false;

        public override void Setup()
        {
            m_CurrentLimitedTimeOffer = m_LimitedTimeOffers[UnityEngine.Random.Range(0, m_LimitedTimeOffers.Count)];

            if (m_CurrentLimitedTimeOffer != null)
            {
                m_CoinCountText.text = m_CurrentLimitedTimeOffer.CoinCount.ToString();
                m_GemCountText.text = m_CurrentLimitedTimeOffer.GemCount.ToString();
                m_TimeFrozeBoosterCountText.text = "x" + m_CurrentLimitedTimeOffer.TimeFrozeBoosterCount.ToString();
                m_WaitressSpeedBoosterCountText.text = "x" + m_CurrentLimitedTimeOffer.WaitressSpeedBoosterCount.ToString();
                m_InstanceOrderFillBoosterCountText.text = "x" + m_CurrentLimitedTimeOffer.InstanceOrderFillBoosterCount.ToString();
                m_PurchaseButtonText.text = InAppManagerV5.GetLocalizedPrice(m_CurrentLimitedTimeOffer.PackageType);

                int level = DataManager.CurrentMapLevelIndex + 1;
                if (m_EnableAfterAndAtLevel <= level)
                {
                    DateTime now = DateTime.UtcNow;
                    string inactiveTimeStamp = DataManager.GetString(c_InactiveTimeStampKey, "");

                    if (string.IsNullOrEmpty(inactiveTimeStamp))
                    {
                        DateTime lastTime = now;
                        if (DateTime.TryParse(DataManager.GetString(c_ActiveTimeStampKey, now.ToString("o")), out DateTime savedTime))
                        {
                            lastTime = savedTime.ToUniversalTime();
                        }
                        else
                        {
                            DataManager.SetString(c_ActiveTimeStampKey, now.ToString("o"));
                            DataManager.SaveData();
                        }

                        TimeSpan timePassed = now - lastTime;
                        if (timePassed.TotalSeconds < m_OfferActiveTimeInSeconds)
                        {
                            m_ActivationDateTime = lastTime;
                            m_IsEnabled = true;
                            m_LimitedTimeOfferButton.SetActive(true);
                            StartCoroutine(Timer());
                        }
                        else
                        {
                            DataManager.SetString(c_InactiveTimeStampKey, now.ToString("o"));
                            DataManager.SaveData();
                            m_IsEnabled = false;
                            m_LimitedTimeOfferButton.SetActive(false);
                        }
                    }
                    else
                    {
                        DateTime lastTime = now;
                        if (DateTime.TryParse(DataManager.GetString(c_InactiveTimeStampKey, now.ToString("o")), out DateTime savedTime))
                        {
                            lastTime = savedTime.ToUniversalTime();
                        }
                        else
                        {
                            DataManager.SetString(c_InactiveTimeStampKey, now.ToString("o"));
                            DataManager.SaveData();
                        }

                        TimeSpan timePassed = now - lastTime;
                        if (timePassed.TotalSeconds < m_OfferInactiveTimeInSeconds)
                        {
                            m_IsEnabled = false;
                            m_LimitedTimeOfferButton.SetActive(false);
                        }
                        else
                        {
                            DataManager.SetString(c_InactiveTimeStampKey, "");
                            DataManager.SetString(c_ActiveTimeStampKey, now.ToString("o"));
                            DataManager.SaveData();
                            m_ActivationDateTime = now;
                            m_IsEnabled = true;
                            m_LimitedTimeOfferButton.SetActive(true);
                            StartCoroutine(Timer());
                        }
                    }
                }
                else
                {
                    m_IsEnabled = false;
                    m_LimitedTimeOfferButton.SetActive(false);
                }
            }
        }

        public override void OpenPopup(Action onCompete)
        {
            m_Popup.SetActive(true);
            SoundManager.PlaySound(SoundType.PopupWhoosh);

            int level = DataManager.CurrentMapLevelIndex + 1;
            GameFirebaseManager.LogEvent("Level_" + level + "_", FirebaseLogType.LimitedTimeOfferPopupOpen);

            m_OpeningSequence.PlaySequence(() =>
            {
                onCompete?.Invoke();
            });
        }

        public void OpenPopup(Action onCompete, bool showAsUpdatable)
        {
            m_ShowAsUpdatable = showAsUpdatable;
            s_HasShownInQueueInThisSession = true;

            m_Popup.SetActive(true);
            SoundManager.PlaySound(SoundType.PopupWhoosh);
            m_OpeningSequence.PlaySequence(() =>
            {
                onCompete?.Invoke();
            });
        }

        public override void ClosePopup(Action onCompete)
        {
            SoundManager.PlaySound(SoundType.PopupWhoosh);

            int level = DataManager.CurrentMapLevelIndex + 1;
            GameFirebaseManager.LogEvent("Level_" + level + "_", FirebaseLogType.LimitedTimeOfferPopupClose);

            m_ClosingSequence.PlaySequence(() =>
            {
                m_Popup.SetActive(false);
                onCompete?.Invoke();
            });
        }

        IEnumerator Timer()
        {
            while (true)
            {
                TimeSpan timePassed = DateTime.UtcNow - m_ActivationDateTime;
                if (timePassed.TotalSeconds <= m_OfferActiveTimeInSeconds)
                {
                    TimeSpan remainingTime = TimeSpan.FromSeconds(m_OfferActiveTimeInSeconds - timePassed.TotalSeconds);
                    //m_TimerText.text = $"{remainingTime.Hours:D2}h {remainingTime.Minutes:D2}m {remainingTime.Seconds:D2}s";
                    if (remainingTime.Days > 0)
                    {
                        m_TimerText.text = $"{remainingTime.Days}d {remainingTime.Hours:D2}h {remainingTime.Minutes:D2}m {remainingTime.Seconds:D2}s";
                    }
                    else if (remainingTime.Hours > 0)
                    {
                        m_TimerText.text = $"{remainingTime.Hours}h {remainingTime.Minutes:D2}m {remainingTime.Seconds:D2}s";
                    }
                    else if (remainingTime.Minutes > 0)
                    {
                        m_TimerText.text = $"{remainingTime.Minutes}m {remainingTime.Seconds:D2}s";
                    }
                    else
                    {
                        m_TimerText.text = $"{remainingTime.Seconds}s";
                    }
                }
                else
                {
                    m_TimerText.text = "0s";
                    m_LimitedTimeOfferButton.SetActive(false);
                    m_IsEnabled = false;
                    DataManager.SetString(c_InactiveTimeStampKey, DateTime.UtcNow.ToString("o"));
                    DataManager.SaveData();
                    break;
                }
                yield return null;
            }
        }

        public void OnPurchaseOfferButton()
        {
            if (m_CurrentLimitedTimeOffer != null)
            {
                InAppManagerV5.Purchase(m_CurrentLimitedTimeOffer.PackageType, () =>
                {
                    DataManager.CoinCurrency += m_CurrentLimitedTimeOffer.CoinCount;
                    DataManager.GemCurrency += m_CurrentLimitedTimeOffer.GemCount;
                    DataManager.TimeFrozeBoosterCount += m_CurrentLimitedTimeOffer.TimeFrozeBoosterCount;
                    DataManager.WaitressSpeedBoosterCount += m_CurrentLimitedTimeOffer.WaitressSpeedBoosterCount;
                    DataManager.InstanceOrderFillBoosterCount += m_CurrentLimitedTimeOffer.InstanceOrderFillBoosterCount;
                    DataManager.SaveData();

                    int? coin = m_CurrentLimitedTimeOffer.CoinCount > 0 ? m_CurrentLimitedTimeOffer.CoinCount : null;
                    int? gem = m_CurrentLimitedTimeOffer.GemCount > 0 ? m_CurrentLimitedTimeOffer.GemCount : null;
                    int? timeFrozeBoosterCount = m_CurrentLimitedTimeOffer.TimeFrozeBoosterCount > 0 ? m_CurrentLimitedTimeOffer.TimeFrozeBoosterCount : null;
                    int? speedBoosterCount = m_CurrentLimitedTimeOffer.WaitressSpeedBoosterCount > 0 ? m_CurrentLimitedTimeOffer.WaitressSpeedBoosterCount : null;
                    int? instanceOrderFillBoosterCount = m_CurrentLimitedTimeOffer.InstanceOrderFillBoosterCount > 0 ? m_CurrentLimitedTimeOffer.InstanceOrderFillBoosterCount : null;

                    UIManager.SetRewardCollectionPopupMessage("Tap to Collect!", RewardCollectionTextPoistion.FarDownMiddle);
                    UIManager.OpenRewardCollectionPopup(coin, gem, null, timeFrozeBoosterCount, instanceOrderFillBoosterCount, speedBoosterCount, null, () =>
                    {
                        SoundManager.PlaySound(SoundType.BigReward);
                    },
                    () =>
                    {
                        StopAllCoroutines();
                        m_LimitedTimeOfferButton.SetActive(false);
                        m_IsEnabled = false;
                        DataManager.SetString(c_InactiveTimeStampKey, DateTime.UtcNow.ToString("o"));
                        DataManager.SaveData();
                        OnCloseButton();
                    });

                    int level = DataManager.CurrentMapLevelIndex + 1;
                    GameFirebaseManager.LogEvent("Level_" + level + "_", FirebaseLogType.LimitedTimeOfferPurchased);

                    GeneralPopupUIManager.OpenPurchaseSuccessPopup();
                },
                () =>
                {
                    GeneralPopupUIManager.OpenPurchaseFailedPopup();
                });
            }
            else
            {
                Debug.LogWarning("Current offer is null");
            }
        }

        public bool ShouldShowInQueue()
        {
            return m_IsEnabled && !s_HasShownInQueueInThisSession;
        }

        public void InsertPurchaseButton(GameObject limitedTimeOfferButton)
        {
            m_LimitedTimeOfferButton = limitedTimeOfferButton;
        }

        public void OnCloseButton()
        {
            if (m_ShowAsUpdatable)
            {
                m_ShowAsUpdatable = false;
                UIManager.ClosePopupAsNextUpdatable<LimitedTimeOfferUIManager>();
            }
            else
            {
                UIManager.ClosePopup<LimitedTimeOfferUIManager>();
            }
        }
    }
}
