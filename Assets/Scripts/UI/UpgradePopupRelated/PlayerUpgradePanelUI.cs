using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using NaughtyAttributes;
using Isometric.Data;
using Isometric.Sound;
using Coffee.UIExtensions;
using UnityEngine.Events;

namespace Isometric.UI
{
    public class PlayerUpgradePanelUI : MonoBehaviour
    {
        [SerializeField, ReadOnly]
        public UpgradePopupUIManager UpgradePopupUIManager;

        [SerializeField, ReadOnly]
        private PlayerUpgradeType m_PlayerUpgradeType;

        [Space, ReadOnly]
        public CurrencyType UpgradeCurrency;
        [ReadOnly]
        public int UpgradeCost;

        [Space]
        public TextMeshProUGUI HeaderText;
        public Image PreviewImage;
        public TextMeshProUGUI UpgradeNameText;
        public TextMeshProUGUI UpgradeValueText;
        public StepFillBarUIHolder StepFillBarUIHolder;
        // public StepFillBarUI StepFillBar;
        public Button UpgradeButton;
        public TextMeshProUGUI UpgradeButtonText;
        public GameObject UpgradeButtonCoin;
        public GameObject UpgradeButtonGem;
        public Button MaxButton;
        public GameObject Tick;
        public ParticleSystem UpgradeEffect;

        [Space]
        public List<ShinyEffectForUGUI> ShinyEffects;

        [ReadOnly]
        public Sprite InfoPreviewSprite;
        [TextArea, ReadOnly]
        public string InfoDiscriptionText;

        [Space, ReadOnly]
        public string NotifiationSeenKey = "";
        public NotificationMainUI m_NotificationMain;

        public UnityEvent OnRecommendation;
        public UnityEvent OnRecommendationOff;
        [ReadOnly]
        public bool IsRecommended = false;


        public PlayerUpgradeType PlayerUpgradeType => m_PlayerUpgradeType;


        public void Setup(PlayerUpgradeType playerUpgradeType)
        {
            m_PlayerUpgradeType = playerUpgradeType;

            UpgradeButton.onClick.RemoveAllListeners();
            UpgradeButton.onClick.AddListener(UpgradePlayer);
        }

        public void SetupNotification(NotificationParentUI notificationParentUI)
        {
            List<NotificationParentUI> notificationParent = new List<NotificationParentUI>();
            notificationParent.Add(notificationParentUI);

            m_NotificationMain.Setup(NotifiationSeenKey, notificationParent);
        }

        public void UpgradePlayer()
        {
            bool isRecommended = IsRecommended;
            OnNotficationSeen();
            SetRecommendationOff();
            if (UpgradeCurrency == CurrencyType.Coin)
            {
                if (DataManager.CoinCurrency >= UpgradeCost)
                {
                    int level = DataManager.CurrentMapLevelIndex + 1;
                    GameFirebaseManager.LogEvent("Level_" + level + "_", FirebaseLogType.UpgradeNurse, "_" + PlayerUpgradeType.ToString());

                    SoundManager.PlaySound(SoundType.Upgrade);
                    // UpgradeEffect.transform.parent = null;
                    // GlobalFunctions.PlayParticleWithCallback(CoroutineManager.Instance, UpgradeEffect, () => Destroy(UpgradeEffect.gameObject));
                    GlobalEventHolder.OnCoinCurrencySpendOnUpgrade?.Invoke(UpgradeCost);
                    DataManager.CoinCurrency -= UpgradeCost;
                    DataManager.SaveData();
                    UpgradePopupUIManager.UpgradePlayer(m_PlayerUpgradeType, this, isRecommended);
                }
                else
                {
                    GeneralPopupUIManager.OpenNotEnoughCoinShopPopup();
                }
            }
            else if (UpgradeCurrency == CurrencyType.Gem)
            {
                if (DataManager.GemCurrency >= UpgradeCost)
                {
                    int level = DataManager.CurrentMapLevelIndex + 1;
                    GameFirebaseManager.LogEvent("Level_" + level + "_", FirebaseLogType.UpgradeNurse, "_" + PlayerUpgradeType.ToString());

                    SoundManager.PlaySound(SoundType.Upgrade);
                    // UpgradeEffect.transform.parent = null;
                    // GlobalFunctions.PlayParticleWithCallback(CoroutineManager.Instance, UpgradeEffect, () => Destroy(UpgradeEffect.gameObject));
                    DataManager.GemCurrency -= UpgradeCost;
                    DataManager.SaveData();
                    UpgradePopupUIManager.UpgradePlayer(m_PlayerUpgradeType, this, isRecommended);
                }
                else
                {
                    GeneralPopupUIManager.OpenNotEnoughGemShopPopup();
                }
            }
        }

        public void PlayUpgradeEffect()
        {
            UpgradeEffect.Play();
        }

        public void OnInfoButton()
        {
            SoundManager.PlaySound(SoundType.ButtonDown);
            OnNotficationSeen();
            UpgradePopupUIManager.OpenInfoPopup(HeaderText.text, InfoDiscriptionText, InfoPreviewSprite);
        }

        public void OnNotficationSeen()
        {
            m_NotificationMain.OnNotficationSeen();
        }

        public void SetRecommendationOff()
        {
            OnRecommendationOff?.Invoke();
            IsRecommended = false;
        }
    }
}
