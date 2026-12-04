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
using System;

namespace Isometric.UI
{
    public class WorkerUpgradePanelUI : MonoBehaviour
    {
        [SerializeField, ReadOnly]
        public UpgradePopupUIManager UpgradePopupUIManager;
        [SerializeField, ReadOnly]
        private DataWorker m_DataWorker;

        

        [Space, ReadOnly]
        public CurrencyType UpgradeCurrency;
        [ReadOnly]
        public int UpgradeCost;

        [Space]
        public TextMeshProUGUI HeaderText;
        public Image PanelImage;
        public Image StandingBaseImage;
        public Image PreviewImage1;
        public Image PreviewImage2;

        public Image LevelImage;
        public TextMeshProUGUI LevelText;

        public Image WorkerOrderSymbolImage;

        public TextMeshProUGUI UpgradeFromText;
        public TextMeshProUGUI UpgradeToText;
        public TextMeshProUGUI UpgradeText;
        public GameObject UpgradeArrow;

        public Button UpgradeButton;
        public Image UpgradeButtonImage;
        public TextMeshProUGUI UpgradeButtonText;
        public GameObject UpgradeButtonCoin;
        public GameObject UpgradeButtonGem;
        public Button MaxButton;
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

        [ReadOnly]
        public bool IsFirst = false;

        [Serializable]
        private class LevelDifficltyInfo
        {
            public int NumberOfWorkers;
            public GameObject Holder;
            public GameObject DifficltyHolder;
            public TextMeshProUGUI DifficltyText;
        }

        [SerializeField] List<LevelDifficltyInfo> m_LevelDifficltyInfos;


        public DataWorker DataWorker => m_DataWorker;


        public void Setup(DataWorker dataWorker)
        {
            m_DataWorker = dataWorker;

            UpgradeButton.onClick.RemoveAllListeners();
            UpgradeButton.onClick.AddListener(UpdateWorker);
        }

        public void SetupNotification(NotificationParentUI notificationParentUI)
        {
            List<NotificationParentUI> notificationParent = new List<NotificationParentUI>();
            notificationParent.Add(notificationParentUI);

            m_NotificationMain.Setup(NotifiationSeenKey, notificationParent);
        }


        public void UpdateWorker()
        {
            bool isRecommended = IsRecommended;
            OnNotficationSeen();
            SetRecommendationOff();
            if (UpgradeCurrency == CurrencyType.Coin)
            {
                if (DataManager.CoinCurrency >= UpgradeCost)
                {
                    int level = DataManager.CurrentMapLevelIndex + 1;
                    GameFirebaseManager.LogEvent("Level_" + level + "_", FirebaseLogType.UpgradeDoctor);

                    SoundManager.PlaySound(SoundType.Upgrade);
                    // UpgradeEffect.transform.parent = null;
                    // GlobalFunctions.PlayParticleWithCallback(CoroutineManager.Instance, UpgradeEffect, () => Destroy(UpgradeEffect.gameObject));
                    GlobalEventHolder.OnCoinCurrencySpendOnUpgrade?.Invoke(UpgradeCost);
                    DataManager.CoinCurrency -= UpgradeCost;
                    DataManager.SaveData();
                    UpgradePopupUIManager.UpgradeWorker(m_DataWorker, this, isRecommended, IsFirst);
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
                    GameFirebaseManager.LogEvent("Level_" + level + "_", FirebaseLogType.UpgradeDoctor);

                    SoundManager.PlaySound(SoundType.Upgrade);
                    // UpgradeEffect.transform.parent = null;
                    // GlobalFunctions.PlayParticleWithCallback(CoroutineManager.Instance, UpgradeEffect, () => Destroy(UpgradeEffect.gameObject));
                    DataManager.GemCurrency -= UpgradeCost;
                    DataManager.SaveData();
                    UpgradePopupUIManager.UpgradeWorker(m_DataWorker, this, isRecommended, IsFirst);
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

        public GameObject SetupLevelDifficlty(int numberOfWorkers, int levelDifficulty)
        {
            LevelDifficltyInfo levelDifficltyInfo = m_LevelDifficltyInfos.Find((x) => x.NumberOfWorkers == numberOfWorkers);
            if(levelDifficltyInfo != null)
            {
                levelDifficltyInfo.Holder.SetActive(true);
                levelDifficltyInfo.DifficltyText.text = levelDifficulty.ToString();
                return levelDifficltyInfo.DifficltyHolder;
            }
            else
            {
                Debug.LogWarning(typeof(LevelDifficltyInfo) + " is null");
                return null;
            }
        }
    }
}
