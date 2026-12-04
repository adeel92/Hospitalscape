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
    public class StarterPackOfferUIManager : UIPopupBase, IUIPopupOpenAsNextUpdatable
    {
        private const string c_ActiveTimeStampKey = "SPO_StarterPackOfferActiveTimeStampKey";
        private const string c_InactiveTimeStampKey = "SPO_StarterPackOfferInactiveTimeStampKey";

        [Serializable]
        private class StarterOfferOffer
        {
            public PurchasingPackageType PackageType;
            public int CoinCount;
            public int GemCount;
            public int HeartHourCount;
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
        [SerializeField] TextMeshProUGUI m_HeartHourCountText;
        [SerializeField] TextMeshProUGUI m_TimeFrozeBoosterCountText;
        [SerializeField] TextMeshProUGUI m_WaitressSpeedBoosterCountText;
        [SerializeField] TextMeshProUGUI m_InstanceOrderFillBoosterCountText;
        [SerializeField] TextMeshProUGUI m_PurchaseButtonText;
        [SerializeField] TextMeshProUGUI m_TimerText;

        [Header("---Parameters---")]
        [SerializeField] int m_EnableAfterAndAtLevel;
        [SerializeField] int m_OfferActiveTimeInSeconds;
        [SerializeField] int m_OfferInactiveTimeInSeconds;


        [SerializeField, ReadOnly] GameObject m_StaterPackOfferButton;
        [SerializeField] List<StarterOfferOffer> m_StarterOffers;

        private StarterOfferOffer m_CurrenyStaterOffer = null;

        private DateTime m_ActivationDateTime;

        static bool s_HasShownInQueueInThisSession = false;
        bool m_IsEnabled = false;
        bool m_ShowAsUpdatable = false;

        public override void Setup()
        {
            m_CurrenyStaterOffer = m_StarterOffers[UnityEngine.Random.Range(0, m_StarterOffers.Count)];

            if (m_CurrenyStaterOffer != null)
            {
                m_CoinCountText.text = m_CurrenyStaterOffer.CoinCount.ToString();
                m_GemCountText.text = m_CurrenyStaterOffer.GemCount.ToString();
                m_HeartHourCountText.text = m_CurrenyStaterOffer.HeartHourCount.ToString() + "H";
                m_TimeFrozeBoosterCountText.text = "x" + m_CurrenyStaterOffer.TimeFrozeBoosterCount.ToString();
                m_WaitressSpeedBoosterCountText.text = "x" + m_CurrenyStaterOffer.WaitressSpeedBoosterCount.ToString();
                m_InstanceOrderFillBoosterCountText.text = "x" + m_CurrenyStaterOffer.InstanceOrderFillBoosterCount.ToString();
                m_PurchaseButtonText.text = InAppManagerV5.GetLocalizedPrice(m_CurrenyStaterOffer.PackageType);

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
                            m_StaterPackOfferButton.SetActive(true);
                            StartCoroutine(Timer());
                        }
                        else
                        {
                            DataManager.SetString(c_InactiveTimeStampKey, now.ToString("o"));
                            DataManager.SaveData();
                            m_IsEnabled = false;
                            m_StaterPackOfferButton.SetActive(false);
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
                            m_StaterPackOfferButton.SetActive(false);
                        }
                        else
                        {
                            DataManager.SetString(c_InactiveTimeStampKey, "");
                            DataManager.SetString(c_ActiveTimeStampKey, now.ToString("o"));
                            DataManager.SaveData();
                            m_ActivationDateTime = now;
                            m_IsEnabled = true;
                            m_StaterPackOfferButton.SetActive(true);
                            StartCoroutine(Timer());
                        }
                    }
                }
                else
                {
                    m_IsEnabled = false;
                    m_StaterPackOfferButton.SetActive(false);
                }
            }
        }

        public override void OpenPopup(Action onCompete)
        {
            m_Popup.SetActive(true);
            SoundManager.PlaySound(SoundType.PopupWhoosh);

            int level = DataManager.CurrentMapLevelIndex + 1;
            GameFirebaseManager.LogEvent("Level_" + level + "_", FirebaseLogType.StaterOfferPopupOpen);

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
            GameFirebaseManager.LogEvent("Level_" + level + "_", FirebaseLogType.StaterOfferPopupClose);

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
                    m_StaterPackOfferButton.SetActive(false);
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
            if (m_CurrenyStaterOffer != null)
            {
                InAppManagerV5.Purchase(m_CurrenyStaterOffer.PackageType, () =>
                {
                    DataManager.CoinCurrency += m_CurrenyStaterOffer.CoinCount;
                    DataManager.GemCurrency += m_CurrenyStaterOffer.GemCount;
                    DataManager.HeartTimeCurrency += (m_CurrenyStaterOffer.HeartHourCount * 60 * 60);
                    DataManager.TimeFrozeBoosterCount += m_CurrenyStaterOffer.TimeFrozeBoosterCount;
                    DataManager.WaitressSpeedBoosterCount += m_CurrenyStaterOffer.WaitressSpeedBoosterCount;
                    DataManager.InstanceOrderFillBoosterCount += m_CurrenyStaterOffer.InstanceOrderFillBoosterCount;
                    DataManager.SaveData();

                    int? coin = m_CurrenyStaterOffer.CoinCount > 0 ? m_CurrenyStaterOffer.CoinCount : null;
                    int? gem = m_CurrenyStaterOffer.GemCount > 0 ? m_CurrenyStaterOffer.GemCount : null;
                    double? heartTimeCurrency = m_CurrenyStaterOffer.HeartHourCount > 0 ? (m_CurrenyStaterOffer.HeartHourCount * 60 * 60) : null;
                    int? timeFrozeBoosterCount = m_CurrenyStaterOffer.TimeFrozeBoosterCount > 0 ? m_CurrenyStaterOffer.TimeFrozeBoosterCount : null;
                    int? speedBoosterCount = m_CurrenyStaterOffer.WaitressSpeedBoosterCount > 0 ? m_CurrenyStaterOffer.WaitressSpeedBoosterCount : null;
                    int? instanceOrderFillBoosterCount = m_CurrenyStaterOffer.InstanceOrderFillBoosterCount > 0 ? m_CurrenyStaterOffer.InstanceOrderFillBoosterCount : null;

                    UIManager.SetRewardCollectionPopupMessage("Tap to Collect!", RewardCollectionTextPoistion.FarDownMiddle);
                    UIManager.OpenRewardCollectionPopup(coin, gem, heartTimeCurrency, timeFrozeBoosterCount, instanceOrderFillBoosterCount, speedBoosterCount, null, () =>
                    {
                        SoundManager.PlaySound(SoundType.BigReward);
                    },
                    () =>
                    {
                        StopAllCoroutines();
                        m_StaterPackOfferButton.SetActive(false);
                        m_IsEnabled = false;
                        DataManager.SetString(c_InactiveTimeStampKey, DateTime.UtcNow.ToString("o"));
                        DataManager.SaveData();
                        OnCloseButton();
                    });

                    int level = DataManager.CurrentMapLevelIndex + 1;
                    GameFirebaseManager.LogEvent("Level_" + level + "_", FirebaseLogType.StaterOfferPurchased);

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

        public void InsertPurchaseButton(GameObject staterOfferButton)
        {
            m_StaterPackOfferButton = staterOfferButton;
        }

        public void OnCloseButton()
        {
            if (m_ShowAsUpdatable)
            {
                m_ShowAsUpdatable = false;
                UIManager.ClosePopupAsNextUpdatable<StarterPackOfferUIManager>();
            }
            else
            {
                UIManager.ClosePopup<StarterPackOfferUIManager>();
            }
        }
    }
}
