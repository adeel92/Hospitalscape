using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.Events;
using TMPro;
using Arc;
using Isometric.Data;

namespace Isometric.UI
{
    public class NoAdsUIManager : UIPopupBase, IUIPopupOpenAsNextUpdatable
    {
        [SerializeField] GameObject m_Popup;
        [SerializeField] PlayDoTweenSequence m_OpeningSequence;
        [SerializeField] PlayDoTweenSequence m_CosingSequence;

        [Header("---NoAds Purchase---")]
        [SerializeField] PurchasingPackageType AdsPackage;
        [SerializeField] TextMeshProUGUI m_PriceText;
        [Header("-Show in queue of popup after the game is related to menu")]
        [SerializeField] bool m_ShouldShowInQueue;
        public UnityEvent OnPurchaseSuccesful;

        static bool s_HasShownInQueueInThisSession = false;
        bool m_IsEnabled = false;
        bool m_ShowAsUpdatable = false;

        public override void Setup()
        {
            if (DataManager.NoAdsPurchase == false &&
                /*AdsController.ShouldNoAdsPopupBeEnabled()*/
                false)
            {
                m_IsEnabled = true;
            }
            else
            {
                m_IsEnabled = false;
            }
            m_PriceText.text = InAppManagerV5.GetLocalizedPrice(AdsPackage);
        }

        public override void OpenPopup(Action onComplete)
        {
            s_HasShownInQueueInThisSession = true;
            m_ShowAsUpdatable = false;

            int level = DataManager.CurrentMapLevelIndex + 1;
            GameFirebaseManager.LogEvent("Level_" + level + "_", FirebaseLogType.NoAdOfferPopupOpen);

            m_Popup.SetActive(true);
            m_OpeningSequence.PlaySequence(() =>
            {
                onComplete?.Invoke();
            });
        }

        public void OpenPopup(Action onComplete, bool showAsUpdatable)
        {
            m_ShowAsUpdatable = showAsUpdatable;
            s_HasShownInQueueInThisSession = true;

            m_Popup.SetActive(true);
            m_OpeningSequence.PlaySequence(() =>
            {
                onComplete?.Invoke();
            });
        }

        public override void ClosePopup(Action onComplete)
        {
            int level = DataManager.CurrentMapLevelIndex + 1;
            GameFirebaseManager.LogEvent("Level_" + level + "_", FirebaseLogType.NoAdOfferPopupClose);

            m_CosingSequence.PlaySequence(() =>
            {
                m_Popup.SetActive(false);
                onComplete?.Invoke();
            });
        }

        public void OnPurchaseButton()
        {
            InAppManagerV5.Purchase(AdsPackage,
            () =>
            {
                DataManager.NoAdsPurchase = true;
                DataManager.SaveData();
                PlayerPrefs.SetInt("RemoveAds", 1);
                GlobalEventHolder.OnNoAdsPurchaseSuccessful?.Invoke();
                OnPurchaseSuccesful?.Invoke();
                GeneralPopupUIManager.OpenPurchaseSuccessPopup();
                int level = DataManager.CurrentMapLevelIndex + 1;
                GameFirebaseManager.LogEvent("Level_" + level + "_", FirebaseLogType.NoAdOfferPurchased);
            },
            () =>
            {
                GeneralPopupUIManager.OpenPurchaseFailedPopup();
            });
        }

        public bool ShouldShowInQueue()
        {
            return m_IsEnabled && !s_HasShownInQueueInThisSession && m_ShouldShowInQueue;
        }

        public void OnClosePopup()
        {
            if (m_ShowAsUpdatable)
            {
                m_ShowAsUpdatable = false;
                UIManager.ClosePopupAsNextUpdatable<NoAdsUIManager>();
            }
            else
            {
                UIManager.ClosePopup<NoAdsUIManager>();
            }
        }
    }
}
