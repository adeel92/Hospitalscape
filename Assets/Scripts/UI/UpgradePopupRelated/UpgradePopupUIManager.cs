using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using NaughtyAttributes;
using Arc;
using Isometric.Data;
using Isometric.Sound;
using Coffee.UIExtensions;

namespace Isometric.UI
{
    public class UpgradePopupUIManager : UIPopupBase
    {
        private static UpgradePopupUIManager s_Instance;

        [Serializable]
        private class UpgradeRecommendationHideInfo
        {
            public MapType MapType;
            public int LevelIndex;
        }

        private enum SideButtonType
        {
            Staff, Stations, Reveneu, Patience
        }

        [Serializable]
        private class SideButtonInfo
        {
            public SideButtonType Type;

            public GameObject Holder;
            public GameObject Selected;
            public Image SelectedIcon;
            public PlayDoTweenSequence SelectedSequence;
            public Button UnselectedButton;
            public Image UnselectedIcon;
            public PlayDoTweenSequence UnselectedSequence;

            [Header("-On category select button offset to the highlighted object")]
            public float HighlightedChildSelectionOffset;
            [AllowNesting, ReadOnly]
            public RectTransform HighlightedChild;


            public bool IsVisibleInViewport(ScrollRect scrollRect, float offsetX)
            {
                if (HighlightedChild == null) return false;

                RectTransform content = scrollRect.content;

                float contentX = content.anchoredPosition.x;
                float childX = HighlightedChild.anchoredPosition.x;

                bool isVisible = childX <= (contentX * -1 ) + offsetX;

                return isVisible;
            }

        }

        [SerializeField] Canvas m_Canvas;

        [Header("---Upgrade Popup---")]
        [SerializeField] GameObject m_Popup;
        [SerializeField] PlayDoTweenSequence m_OpeningSequence;
        [SerializeField] PlayDoTweenSequence m_ClosingSequence;
        [SerializeField] DataMapUpdate m_DataMapUpdate;
        [SerializeField] DataUpgradeRecommendation m_DataUpgradeRecommendation;
        // [SerializeField, ReadOnly] bool m_ShowUpgradeRecommendation = true;
        [SerializeField] List<UpgradeRecommendationHideInfo> m_UpgradeRecommendationHideInfo = new();
        [SerializeField] ScrollRect m_ScrollRect;
        [SerializeField] Transform m_PanelHolder;
        [SerializeField] GameObject m_FirstHolding;
        [SerializeField] float m_ScrollDuration;
        [SerializeField] Ease m_ScrollEase;
        [SerializeField] float m_ContentAutoSelectOffset = 50f; // Offset to adjust selection trigger
        [SerializeField] TextMeshProUGUI m_LevelText;
        /* [SerializeField] GameObject m_LevelDifficultyHolder;
        [SerializeField] TextMeshProUGUI m_LevelDifficultyText; */
        [SerializeField] GameObject m_PlayButton;
        [SerializeField] GameObject m_PlayLockedButton;
        [SerializeField] List<SideButtonInfo> m_SideButtonsInfo;
        [ReadOnly] private SideButtonInfo m_CurrentSelectedSideButton;

        [SerializeField] NotificationParentUI m_NotificationStaff;
        [SerializeField] NotificationParentUI m_NotificationStations;
        [SerializeField] NotificationParentUI m_NotificationRevenue;
        [SerializeField] NotificationParentUI m_NotificationPatience;

        [Space]
        [SerializeField] ShinyEffectForUGUIEnabler m_ShinyEffectEnabler;


        [Header("---Info Popup---")]
        [SerializeField] GameObject m_InfoPopup;
        [SerializeField] PlayDoTweenSequence m_InfoPopupOpeningSequence;
        [SerializeField] PlayDoTweenSequence m_InfoPopupClosingSequence;
        // [SerializeField] TextMeshProUGUI m_InfoHeaderText;
        [SerializeField] TextMeshProUGUI m_InfoDiscriptionText;
        [SerializeField] Image m_InfoPreview;

        [Header("---Map Complete Popup---")]
        [SerializeField] GameObject m_MapCompletePopup;
        [SerializeField] PlayDoTweenSequence m_MapCompleteOpeningSequence;
        [SerializeField] PlayDoTweenSequence m_MapCompleteClosingSequence;

        [Header("---Worker Upgrade Empty Panel---")]
        [SerializeField] GameObject m_LockedWorkerUpgradePanelUIPrefab;
        private GameObject m_LevelDifficultyHolder;

        [Header("---Target Info---")]
        [SerializeField] GameObject m_TargetInfoPopup;
        [SerializeField] PlayDoTweenSequence m_TargetInfoPopupOpeningSequence;
        [SerializeField] PlayDoTweenSequence m_TargetInfoPopupClosingSequence;
        [SerializeField] ChildResizer m_GoalChildResizer;
        // [SerializeField] GameObject m_GoalPlayButtonObj;
        // [SerializeField] GameObject m_GoalCrossButtonObj;
        [SerializeField] GameObject m_CoinTargetHolder;
        [SerializeField] TextMeshProUGUI m_CoinTargetText;
        [SerializeField] GameObject m_CustomerTargetHolder;
        [SerializeField] TextMeshProUGUI m_CustomerTargetText;
        [SerializeField] GameObject m_TimeConstraintHolder;
        [SerializeField] TextMeshProUGUI m_TimerConstraintText;
        [SerializeField] GameObject m_CustomerConstraintHolder;
        [SerializeField] TextMeshProUGUI m_CustomerConstraintText;
        [SerializeField] GameObject m_DoNotLoseCustomerConstraint;

        public Action OnUpgradePopupOpened;


        private List<PlayerUpgradePanelUI> m_PlayerUpgradePanelsUI;
        private List<ChairCapacityUpgradePanelUI> m_ChairCapacityUpgradePanelsUI;
        private List<WorkerUpgradePanelUI> m_WorkerUpgradePanelsUI;
        private List<StationUpgradePanelUI> m_StationUpgradePanelsUI;
        private List<StationUpgradePanelUI> m_StationUpgradeRevenuePanelsUI;
        private List<PatienceUpgradePanelUI> m_PatienceUpgradePanelsUI;

        private void Awake()
        {
            if (s_Instance == null)
            {
                s_Instance = this;
                m_ChairCapacityUpgradePanelsUI = new List<ChairCapacityUpgradePanelUI>();
            }
        }

        public override void Setup()
        {
            foreach (Transform child in m_PanelHolder.transform)
            {
                if(m_FirstHolding != child.gameObject)
                {
                    Destroy(child.gameObject);
                }
            }

            if (DataManager.GetCurrentDataLevel() == null)
            {
                m_LevelText.text = "Level # " + (DataManager.CurrentMapLevelIndex);
            }
            else
            {
                m_LevelText.text = "Level # " + (DataManager.CurrentMapLevelIndex + 1);
            }
            // m_LevelDifficultyText.text = DataManager.CurrentMapLevelDifficulty.ToString();

            m_PlayerUpgradePanelsUI = m_DataMapUpdate.GetAndSetPlayerUpgradePanels(m_PanelHolder);
            foreach (var panel in m_PlayerUpgradePanelsUI)
            {
                if(panel.ShinyEffects.Count > 0)
                {
                    foreach(ShinyEffectForUGUI shineEffect in panel.ShinyEffects)
                    {
                        m_ShinyEffectEnabler.AddShinyEffect(shineEffect);
                    }
                }
                panel.UpgradePopupUIManager = this;
                panel.SetupNotification(m_NotificationStaff);
            }

            ChairCapacityUpgradePanelUI chairSalonCapacityUpgradePanelUI = m_DataMapUpdate.GetAndSetChairCapacityUpgradePanel(m_PanelHolder, ChairUpgradeType.Hospital, true);
            if(chairSalonCapacityUpgradePanelUI != null)
            {
                m_ChairCapacityUpgradePanelsUI.Add(chairSalonCapacityUpgradePanelUI);
            }

            ChairCapacityUpgradePanelUI chairCafeCapacityUpgradePanelUI = m_DataMapUpdate.GetAndSetChairCapacityUpgradePanel(m_PanelHolder, ChairUpgradeType.Cafe, true);
            if(chairCafeCapacityUpgradePanelUI != null)
            {
                m_ChairCapacityUpgradePanelsUI.Add(chairCafeCapacityUpgradePanelUI);
            }

            foreach (var panel in m_ChairCapacityUpgradePanelsUI)
            {
                if(panel.ShinyEffects.Count > 0)
                {
                    foreach(ShinyEffectForUGUI shineEffect in panel.ShinyEffects)
                    {
                        m_ShinyEffectEnabler.AddShinyEffect(shineEffect);
                    }
                }
                panel.UpgradePopupUIManager = this;
                panel.SetupNotification(m_NotificationStaff);
            }

            m_WorkerUpgradePanelsUI = m_DataMapUpdate.GetAndSetWorkerUpgradePanels(m_PanelHolder);
            int i = 0;
            foreach (var panel in m_WorkerUpgradePanelsUI)
            {
                if(i == 0)
                {
                    panel.IsFirst = true;
                    i++;
                }

                if(panel.ShinyEffects.Count > 0)
                {
                    foreach(ShinyEffectForUGUI shineEffect in panel.ShinyEffects)
                    {
                        m_ShinyEffectEnabler.AddShinyEffect(shineEffect);
                    }
                }
                panel.UpgradePopupUIManager = this;
                panel.SetupNotification(m_NotificationStaff);
            }
            SetupWorkerLockedPanel();

            m_StationUpgradePanelsUI = m_DataMapUpdate.GetAndSetStationUpgradePanels(m_PanelHolder, StationUpgradeType.StationUpgradeType1);

            foreach (var panel in m_StationUpgradePanelsUI)
            {
                if(panel.ShinyEffects.Count > 0)
                {
                    foreach(ShinyEffectForUGUI shineEffect in panel.ShinyEffects)
                    {
                        m_ShinyEffectEnabler.AddShinyEffect(shineEffect);
                    }
                }
                panel.UpgradePopupUIManager = this;
                panel.SetupNotification(m_NotificationStations);
            }

            m_StationUpgradeRevenuePanelsUI = m_DataMapUpdate.GetAndSetStationUpgradePanels(m_PanelHolder, StationUpgradeType.StationUpgradeType2);

            foreach (var panel in m_StationUpgradeRevenuePanelsUI)
            {
                if(panel.ShinyEffects.Count > 0)
                {
                    foreach(ShinyEffectForUGUI shineEffect in panel.ShinyEffects)
                    {
                        m_ShinyEffectEnabler.AddShinyEffect(shineEffect);
                    }
                }
                panel.UpgradePopupUIManager = this;
                panel.SetupNotification(m_NotificationRevenue);
            }

            m_PatienceUpgradePanelsUI = m_DataMapUpdate.GetAndSetPatienceUpgradePanels(m_PanelHolder);

            foreach (var panel in m_PatienceUpgradePanelsUI)
            {
                if(panel.ShinyEffects.Count > 0)
                {
                    foreach(ShinyEffectForUGUI shineEffect in panel.ShinyEffects)
                    {
                        m_ShinyEffectEnabler.AddShinyEffect(shineEffect);
                    }
                }
                panel.UpgradePopupUIManager = this;
                panel.SetupNotification(m_NotificationPatience);
            }

            foreach (var sideButtonInfo in m_SideButtonsInfo)
            {
                if (sideButtonInfo.Type == SideButtonType.Staff
                    && m_PlayerUpgradePanelsUI.Count > 0)
                {
                    sideButtonInfo.HighlightedChild = m_PlayerUpgradePanelsUI[0].GetComponent<RectTransform>();
                    sideButtonInfo.UnselectedButton.onClick.RemoveAllListeners();
                    sideButtonInfo.UnselectedButton.onClick.AddListener(() => 
                    {
                        SoundManager.PlaySound(SoundType.ButtonDown);
                        ScrollTo(sideButtonInfo.HighlightedChild, sideButtonInfo.HighlightedChildSelectionOffset);
                    });
                }
                else if (sideButtonInfo.Type == SideButtonType.Stations
                   && m_StationUpgradePanelsUI.Count > 0)
                {
                    sideButtonInfo.HighlightedChild = m_StationUpgradePanelsUI[0].GetComponent<RectTransform>();
                    sideButtonInfo.UnselectedButton.onClick.RemoveAllListeners();
                    sideButtonInfo.UnselectedButton.onClick.AddListener(() => 
                    { 
                        SoundManager.PlaySound(SoundType.ButtonDown);
                        ScrollTo(sideButtonInfo.HighlightedChild, sideButtonInfo.HighlightedChildSelectionOffset);
                    });
                }
                else if (sideButtonInfo.Type == SideButtonType.Reveneu
                   && m_StationUpgradeRevenuePanelsUI.Count > 0)
                {
                    sideButtonInfo.HighlightedChild = m_StationUpgradeRevenuePanelsUI[0].GetComponent<RectTransform>();
                    sideButtonInfo.UnselectedButton.onClick.RemoveAllListeners();
                    sideButtonInfo.UnselectedButton.onClick.AddListener(() => 
                    { 
                        SoundManager.PlaySound(SoundType.ButtonDown);
                        ScrollTo(sideButtonInfo.HighlightedChild, sideButtonInfo.HighlightedChildSelectionOffset);
                    });
                }
                else if (sideButtonInfo.Type == SideButtonType.Patience
                    && m_PatienceUpgradePanelsUI.Count > 0)
                {
                    sideButtonInfo.HighlightedChild = m_PatienceUpgradePanelsUI[0].GetComponent<RectTransform>();
                    sideButtonInfo.UnselectedButton.onClick.RemoveAllListeners();
                    sideButtonInfo.UnselectedButton.onClick.AddListener(() => 
                    { 
                        SoundManager.PlaySound(SoundType.ButtonDown);
                        ScrollTo(sideButtonInfo.HighlightedChild, sideButtonInfo.HighlightedChildSelectionOffset);
                    });
                }
                else
                {
                    sideButtonInfo.Holder.SetActive(false);
                }
            }

            DataLevel currentLevel = DataManager.GetCurrentDataLevel();
            if (currentLevel != null)
            {
                m_PlayButton.SetActive(true);
                m_PlayLockedButton.SetActive(false);
            }
            else
            {
                m_PlayButton.SetActive(false);
                m_PlayLockedButton.SetActive(true);
            }

            SetupLevelDifficulty();
            SetupTargetGoal();
            ResetScroll();
        }

        private void SetupLevelDifficulty()
        {
            int numberOfChefsUnlocked = m_WorkerUpgradePanelsUI.Count;
            int levelDifficulty = DataManager.CurrentMapLevelDifficulty;

            if(m_WorkerUpgradePanelsUI.Count > 0)
            {
                WorkerUpgradePanelUI workerPanel = m_WorkerUpgradePanelsUI.Find((x) => x.IsFirst);
                if(workerPanel  != null)
                {
                    m_LevelDifficultyHolder = workerPanel.SetupLevelDifficlty(numberOfChefsUnlocked, levelDifficulty);
                }
            }
        }

        private void SetupWorkerLockedPanel()
        {
            if(m_WorkerUpgradePanelsUI.Count < 5)
            {
                Instantiate(m_LockedWorkerUpgradePanelUIPrefab, m_PanelHolder);
            }
        }

        private void SetupTargetGoal()
        {
            DataLevel dataLevel = DataManager.GetCurrentDataLevel();

            // m_GoalPlayButtonObj.SetActive(false);
            // m_GoalCrossButtonObj.SetActive(true);
            m_CoinTargetHolder.SetActive(false);
            m_CustomerTargetHolder.SetActive(false);

            m_TimeConstraintHolder.SetActive(false);
            m_CustomerConstraintHolder.SetActive(false);
            m_DoNotLoseCustomerConstraint.SetActive(false);

            if (dataLevel != null)
            {
                if (dataLevel.LevelGoal.GoalType == LevelGoalType.CollectCoins)
                {
                    m_CoinTargetHolder.SetActive(true);
                    m_CoinTargetText.text = dataLevel.LevelGoal.NumberCoinsToCollect.ToString();
                }
                else if (dataLevel.LevelGoal.GoalType == LevelGoalType.ServeCustomers)
                {
                    m_CustomerTargetHolder.SetActive(true);
                    m_CustomerTargetText.text = dataLevel.LevelGoal.NumberOfCustomersToServe.ToString();
                }

                foreach (var levelConstraintInfo in dataLevel.LevelConstraintInfos)
                {
                    if (levelConstraintInfo.ConstraintType == LevelConstraintType.TimeConstraint
                        && m_TimeConstraintHolder.activeSelf == false)
                    {
                        m_TimeConstraintHolder.SetActive(true);
                        m_TimerConstraintText.text = levelConstraintInfo.TimeConstraints.FormatTimeMSS();
                    }
                    else if (levelConstraintInfo.ConstraintType == LevelConstraintType.NumberOfCustomers
                        && m_CustomerConstraintHolder.activeSelf == false)
                    {
                        m_CustomerConstraintHolder.SetActive(true);
                        m_CustomerConstraintText.text = levelConstraintInfo.NumberOfCustomers.FormatNumberMB();
                    }
                    else if (levelConstraintInfo.ConstraintType == LevelConstraintType.DoNotLoseCustomer
                        && m_DoNotLoseCustomerConstraint.activeSelf == false)
                    {
                        m_DoNotLoseCustomerConstraint.SetActive(true);
                    }
                }

                m_GoalChildResizer.Resize();
            }
        }

        public void SetupUpgradeRecommendation(bool shouldScrollFocus)
        {
            // if (Tutorial.TutorialManager.IsInTutorial()) return;
            bool hideRecommendations = false;
            if(m_UpgradeRecommendationHideInfo.Count > 0)
            {
                MapType currentMapType = DataManager.CurrentMapType;
                int levelIndex = DataManager.CurrentMapLevelIndex;
                hideRecommendations = m_UpgradeRecommendationHideInfo.Find(x => x.MapType == currentMapType && x.LevelIndex == levelIndex) != null;
            }
            if(hideRecommendations)
            {
                return;
            }

            List<PlayerUpgradePanelUI> temPlayerUpgradePanelsUI = GlobalFunctions.ListShallowCopy(m_PlayerUpgradePanelsUI);
            ChairCapacityUpgradePanelUI temChairCapacityUpgradePanelUI = null;
            if (m_ChairCapacityUpgradePanelsUI != null &&
                m_ChairCapacityUpgradePanelsUI.Count > 0)
            {
                temChairCapacityUpgradePanelUI = m_ChairCapacityUpgradePanelsUI[0];
            }
            List<WorkerUpgradePanelUI> temChefUpgradePanelsUI = GlobalFunctions.ListShallowCopy(m_WorkerUpgradePanelsUI);

            List<StationUpgradePanelUI> temStationUpgradePanelUI = new List<StationUpgradePanelUI>();

            foreach (var item in m_StationUpgradePanelsUI)
            {
                temStationUpgradePanelUI.Add(item);
            }

            foreach (var item in m_StationUpgradeRevenuePanelsUI)
            {
                temStationUpgradePanelUI.Add(item);
            }

            List<PatienceUpgradePanelUI> temPatienceUpgradePanelsUI = GlobalFunctions.ListShallowCopy(m_PatienceUpgradePanelsUI);

            /* List<PurchaseOfferPanelUI> temPurchaseOfferPanelUI = new List<PurchaseOfferPanelUI>();

            foreach (var purchaseOfferInfo in m_PurchaseOffersInfo)
            {
                if (purchaseOfferInfo.PurchaseOfferPanelUIInstantiated != null)
                {
                    temPurchaseOfferPanelUI.Add(purchaseOfferInfo.PurchaseOfferPanelUIInstantiated);
                }
            } */

            try
            {
                m_DataUpgradeRecommendation.SetUpgradeRecommendation(temPlayerUpgradePanelsUI, temChairCapacityUpgradePanelUI, temChefUpgradePanelsUI, temStationUpgradePanelUI, temPatienceUpgradePanelsUI, /* temPurchaseOfferPanelUI, */ this, shouldScrollFocus);
            }
            catch (Exception ex)
            {
                Debug.LogError("SetUpgradeRecommendation error: " + ex);
            }
        }

        public override void OpenPopup(Action callback)
        {
            SoundManager.PlaySound(SoundType.PopupWhoosh);
            ResetScroll();
            m_Popup.SetActive(true);
            SetupUpgradeRecommendation(true);
            m_OpeningSequence.PlaySequence(() =>
            {
                callback?.Invoke();
                OnUpgradePopupOpened?.Invoke();
            });
        }

        public override void ClosePopup(Action callback)
        {
            SoundManager.PlaySound(SoundType.PopupWhoosh);
            m_ClosingSequence.PlaySequence(() =>
            {
                m_Popup.SetActive(false);
                callback?.Invoke();
            });
        }

        public void OnCloseUpgradePopupButton()
        {
            UIManager.CloseUpgradePopup();
        }

        public void OnPlayButton()
        {
            DataLevel currrentLevel = DataManager.GetCurrentDataLevel();
            if (currrentLevel == null)
            {
                OpenMapCompletePopup();
            }
            else
            {
                if (HeartTimeCurrencyCounter.HasHeartTimeCurrency() || DataManager.HeartCurrency > 0)
                {
                    HeartCurrencyUIController.SetValueForShouldBeMinusOne(true);
                    UIManager.UIInteractionOff();
                    ClosePopup(() =>
                    {
                        UIManager.UIInteractionOn();
                        UIManager.SetupForGameplay();
                    });
                }
                else
                {
                    GeneralPopupUIManager.OpenNoMoreHeartPopup();
                }
            }
        }


        #region Upgrade Related
        public void UpgradePlayer(PlayerUpgradeType PlayerUpgradeType, PlayerUpgradePanelUI playerUpgradePanelUI, bool shouldRecommendNext)
        {
            int index = m_PlayerUpgradePanelsUI.IndexOf(playerUpgradePanelUI);
            PlayerUpgradePanelUI newPlayerUpgradePanelUI = m_DataMapUpdate.UpgradePlayerProperty(PlayerUpgradeType, playerUpgradePanelUI);
            newPlayerUpgradePanelUI.UpgradePopupUIManager = this;
            m_PlayerUpgradePanelsUI[index] = newPlayerUpgradePanelUI;
            newPlayerUpgradePanelUI.PlayUpgradeEffect();
            newPlayerUpgradePanelUI.SetupNotification(m_NotificationStaff);

            if(newPlayerUpgradePanelUI.ShinyEffects.Count > 0)
            {
                foreach(ShinyEffectForUGUI shineEffect in newPlayerUpgradePanelUI.ShinyEffects)
                {
                    m_ShinyEffectEnabler.AddShinyEffect(shineEffect);
                }
            }

            if (index == 0)
            {
                SideButtonInfo sideButton = m_SideButtonsInfo.Find((x) => x.Type == SideButtonType.Staff);
                if (sideButton != null)
                {
                    sideButton.HighlightedChild = newPlayerUpgradePanelUI.GetComponent<RectTransform>();
                }
            }

            if (shouldRecommendNext)
            {
                SetupUpgradeRecommendation(true);
            }
        }

        public void UpgradeChairCapacity(ChairCapacityUpgradePanelUI chairCapacityUpgradePanelUI, bool shouldRecommendNext)
        {
            m_ChairCapacityUpgradePanelsUI.Remove(chairCapacityUpgradePanelUI);
            ChairCapacityUpgradePanelUI newChairCapacityUpgradePanelUI = m_DataMapUpdate.UpgradeChairCapacityProperty(chairCapacityUpgradePanelUI);
            newChairCapacityUpgradePanelUI.UpgradePopupUIManager = this;
            m_ChairCapacityUpgradePanelsUI.Add(newChairCapacityUpgradePanelUI);
            newChairCapacityUpgradePanelUI.PlayUpgradeEffect();
            newChairCapacityUpgradePanelUI.SetupNotification(m_NotificationStaff);

            if (shouldRecommendNext)
            {
                SetupUpgradeRecommendation(true);
            }

            if(newChairCapacityUpgradePanelUI.ShinyEffects.Count > 0)
            {
                foreach(ShinyEffectForUGUI shineEffect in newChairCapacityUpgradePanelUI.ShinyEffects)
                {
                    m_ShinyEffectEnabler.AddShinyEffect(shineEffect);
                }
            }
        }


        public void UpgradeWorker(DataWorker dataWorker, WorkerUpgradePanelUI workerUpgradePanelUI, bool shouldRecommendNext, bool isFirst)
        {
            m_WorkerUpgradePanelsUI.Remove(workerUpgradePanelUI);
            WorkerUpgradePanelUI newWorkerUpgradePanelUI = m_DataMapUpdate.UpgradeWorkerServingDurationProperty(dataWorker, workerUpgradePanelUI);
            newWorkerUpgradePanelUI.UpgradePopupUIManager = this;
            m_WorkerUpgradePanelsUI.Add(newWorkerUpgradePanelUI);
            newWorkerUpgradePanelUI.PlayUpgradeEffect();
            newWorkerUpgradePanelUI.SetupNotification(m_NotificationStaff);
            newWorkerUpgradePanelUI.IsFirst = isFirst;

            if (shouldRecommendNext)
            {
                SetupUpgradeRecommendation(true);
            }

            SetupLevelDifficulty();

            if(newWorkerUpgradePanelUI.ShinyEffects.Count > 0)
            {
                foreach(ShinyEffectForUGUI shineEffect in newWorkerUpgradePanelUI.ShinyEffects)
                {
                    m_ShinyEffectEnabler.AddShinyEffect(shineEffect);
                }
            }
        }

        public void UpgradeStation(DataStation dataStaion, StationUpgradeType stationUpgradeType, StationUpgradePanelUI stationUpgradePanelUI, bool shouldRecommendNext)
        {
            int index = 0;
            if (stationUpgradeType == StationUpgradeType.StationUpgradeType1)
            {
                index = m_StationUpgradePanelsUI.IndexOf(stationUpgradePanelUI);
            }
            else
            {
                index = m_StationUpgradeRevenuePanelsUI.IndexOf(stationUpgradePanelUI);
            }

            StationUpgradePanelUI newStationUpgradePanelUI = m_DataMapUpdate.UpgradeStationProperty(dataStaion, stationUpgradeType, stationUpgradePanelUI);

            newStationUpgradePanelUI.UpgradePopupUIManager = this;

            if (stationUpgradeType == StationUpgradeType.StationUpgradeType1)
            {
                m_StationUpgradePanelsUI[index] = newStationUpgradePanelUI;
                newStationUpgradePanelUI.SetupNotification(m_NotificationStations);
                if (index == 0)
                {
                    SideButtonInfo sideButton = m_SideButtonsInfo.Find((x) => x.Type == SideButtonType.Stations);
                    if (sideButton != null)
                    {
                        sideButton.HighlightedChild = newStationUpgradePanelUI.GetComponent<RectTransform>();
                    }
                }
            }
            else
            {
                m_StationUpgradeRevenuePanelsUI[index] = newStationUpgradePanelUI;
                newStationUpgradePanelUI.SetupNotification(m_NotificationRevenue);

                if (index == 0)
                {
                    SideButtonInfo sideButton = m_SideButtonsInfo.Find((x) => x.Type == SideButtonType.Reveneu);
                    if (sideButton != null)
                    {
                        sideButton.HighlightedChild = newStationUpgradePanelUI.GetComponent<RectTransform>();
                    }
                }
            }

            newStationUpgradePanelUI.PlayUpgradeEffect();

            if (shouldRecommendNext)
            {
                SetupUpgradeRecommendation(true);
            }

            if(newStationUpgradePanelUI.ShinyEffects.Count > 0)
            {
                foreach(ShinyEffectForUGUI shineEffect in newStationUpgradePanelUI.ShinyEffects)
                {
                    m_ShinyEffectEnabler.AddShinyEffect(shineEffect);
                }
            }
        }

        public void UpgradePatience(DataPatience dataPatience, PatienceUpgradePanelUI patienceUpgradePanelUI, bool shouldRecommendNext)
        {
            m_PatienceUpgradePanelsUI.Remove(patienceUpgradePanelUI);
            PatienceUpgradePanelUI newPatienceUpgradePanelUI = m_DataMapUpdate.UpgradePatienceUpgradePanel(dataPatience, patienceUpgradePanelUI);
            newPatienceUpgradePanelUI.UpgradePopupUIManager = this;
            m_PatienceUpgradePanelsUI.Add(newPatienceUpgradePanelUI);
            newPatienceUpgradePanelUI.PlayUpgradeEffect();
            newPatienceUpgradePanelUI.SetupNotification(m_NotificationPatience);

            if (shouldRecommendNext)
            {
                SetupUpgradeRecommendation(true);
            }

            if(newPatienceUpgradePanelUI.ShinyEffects.Count > 0)
            {
                foreach(ShinyEffectForUGUI shineEffect in newPatienceUpgradePanelUI.ShinyEffects)
                {
                    m_ShinyEffectEnabler.AddShinyEffect(shineEffect);
                }
            }
        }
        #endregion

        #region Scroll Related
        public void ResetScroll()
        {
            //m_ScrollRect.horizontalNormalizedPosition = 0f;
            RectTransform content = m_ScrollRect.content;
            Vector2 anchorPosition = content.anchoredPosition;
            anchorPosition.x = 0;
            content.anchoredPosition = anchorPosition;

            foreach (var sideButtonInfo in m_SideButtonsInfo)
            {
                if (sideButtonInfo.Type == SideButtonType.Staff)
                {
                    sideButtonInfo.Selected.SetActive(true);    //mrcHefF
                    m_CurrentSelectedSideButton = sideButtonInfo;
                    // m_CurrentSelectedSideButton.UnselectedSequence?.Stop();
                    m_CurrentSelectedSideButton.SelectedSequence?.PlaySequence();
                    sideButtonInfo.UnselectedButton.gameObject.SetActive(false);    //mrcHefF
                }
                else
                {
                    /* Image selectedBar = sideButtonInfo.Selected.GetComponent<Image>();
                    selectedBar.color = new Color(selectedBar.color.r, selectedBar.color.g, selectedBar.color.b, 0f);
                    Image selectedBarIcon = sideButtonInfo.Selected.GetComponent<Image>();
                    selectedBarIcon.color = new Color(selectedBarIcon.color.r, selectedBarIcon.color.g, selectedBarIcon.color.b, 0f); */
                    sideButtonInfo.Selected.SetActive(false);   //mrcHefF
                    sideButtonInfo.UnselectedButton.gameObject.SetActive(true); //mrcHefF
                    // sideButtonInfo.SelectedSequence?.Stop();
                    // sideButtonInfo.UnselectedSequence?.PlaySequence();
                }
            }
        }

        public void OnScrollChanged()
        {
            SideButtonInfo selectedSideButton = m_SideButtonsInfo[0];
            foreach (var sideButtonInfo in m_SideButtonsInfo)
            {
                sideButtonInfo.Selected.SetActive(false);   //mrcHefF
                sideButtonInfo.UnselectedButton.gameObject.SetActive(true); //mrcHefF
                // sideButtonInfo.UnselectedSequence?.PlaySequence();
                if (sideButtonInfo.IsVisibleInViewport(m_ScrollRect, m_ContentAutoSelectOffset))
                {
                    selectedSideButton = sideButtonInfo;
                }
            }

            selectedSideButton.Selected.SetActive(true);    //mrcHefF
            if(m_CurrentSelectedSideButton != selectedSideButton)
            {
                m_CurrentSelectedSideButton.UnselectedSequence?.PlaySequence();
                selectedSideButton.SelectedSequence?.PlaySequence();
                m_CurrentSelectedSideButton = selectedSideButton;
            }
            selectedSideButton.UnselectedButton.gameObject.SetActive(false);    //mrcHefF
        }

        public void ScrollTo(RectTransform target, float xOffset)
        {
            RectTransform contentHolder = m_ScrollRect.content;
            Vector3 targetLocalPosition = contentHolder.InverseTransformPoint(target.position);
            float adjustedX = targetLocalPosition.x + xOffset;
            float normalizedX = Mathf.Clamp01(adjustedX / contentHolder.rect.width);
            if (m_ScrollRect.horizontal)
            {
                m_ScrollRect.DOKill();
                m_ScrollRect.DOHorizontalNormalizedPos(normalizedX, m_ScrollDuration).SetEase(m_ScrollEase);
            }
        }

        public void TryScrollTo(RectTransform target, float xOffset)
        {
            if (m_ScrollRect == null || m_ScrollRect.content == null || target == null) return;

            RectTransform content = m_ScrollRect.content;
            RectTransform viewport = m_ScrollRect.viewport != null ? m_ScrollRect.viewport : m_ScrollRect.GetComponent<RectTransform>();

            LayoutRebuilder.ForceRebuildLayoutImmediate(content);

            Vector3 targetLocalPos = content.InverseTransformPoint(target.position);

            float contentWidth = content.rect.width;
            float viewportWidth = viewport.rect.width;

            if (contentWidth <= viewportWidth)
            {
                if (m_ScrollRect.horizontal)
                {
                    m_ScrollRect.DOKill();
                    m_ScrollRect.DOHorizontalNormalizedPos(0f, m_ScrollDuration).SetEase(m_ScrollEase);
                }
                return;
            }

            float leftEdgeLocalX = -contentWidth * content.pivot.x;
            float targetFromLeft = targetLocalPos.x - leftEdgeLocalX;
            float desiredContentLeft = targetFromLeft - (viewportWidth * 0.5f) + xOffset;
            float maxScrollable = contentWidth - viewportWidth;
            float normalized = Mathf.Clamp01(desiredContentLeft / maxScrollable);

            if (m_ScrollRect.horizontal)
            {
                m_ScrollRect.DOKill();
                m_ScrollRect.DOHorizontalNormalizedPos(normalized, m_ScrollDuration).SetEase(m_ScrollEase);
            }
        }
        #endregion

        #region InfoPopup
        public void OpenInfoPopup(string headerText, string discriptionText, Sprite previewSprite)
        {
            // m_InfoHeaderText.text = headerText;
            m_InfoDiscriptionText.text = discriptionText;
            m_InfoPreview.sprite = previewSprite;

            SoundManager.PlaySound(SoundType.PopupWhoosh);
            UIManager.UIInteractionOff();
            m_InfoPopup.SetActive(true);
            m_InfoPopupOpeningSequence.PlaySequence(() =>
            {
                UIManager.UIInteractionOn();
            });
        }

        public void CloseInfoPopup()
        {
            SoundManager.PlaySound(SoundType.PopupWhoosh);
            UIManager.UIInteractionOff();
            m_InfoPopupClosingSequence.PlaySequence(() =>
            {
                m_InfoPopup.SetActive(false);
                UIManager.UIInteractionOn();
            });
        }
        #endregion

        #region Target Info Popup
        public void OpenTargetInfoPopup()
        {
            SoundManager.PlaySound(SoundType.ButtonDown);
            SoundManager.PlaySound(SoundType.PopupWhoosh);
            UIManager.UIInteractionOff();
            m_TargetInfoPopup.SetActive(true);
            m_TargetInfoPopupOpeningSequence.PlaySequence(() =>
            {
                UIManager.UIInteractionOn();
            });
        }

        public void CloseTargetInfoPopup()
        {
            SoundManager.PlaySound(SoundType.PopupWhoosh);
            UIManager.UIInteractionOff();
            m_TargetInfoPopupClosingSequence.PlaySequence(() =>
            {
                m_TargetInfoPopup.SetActive(false);
                UIManager.UIInteractionOn();
            });
        }
        #endregion

        #region MapComplete Popup
        public void OpenMapCompletePopup()
        {
            SoundManager.PlaySound(SoundType.PopupWhoosh);
            UIManager.UIInteractionOff();
            m_MapCompletePopup.SetActive(true);
            m_MapCompleteOpeningSequence.PlaySequence(() =>
            {
                UIManager.UIInteractionOn();
            });
        }

        public void CloseMapCompletePopup()
        {
            SoundManager.PlaySound(SoundType.PopupWhoosh);
            UIManager.UIInteractionOff();
            m_MapCompleteClosingSequence.PlaySequence(() =>
            {
                m_MapCompletePopup.SetActive(false);
                UIManager.UIInteractionOn();
            });
        }
        #endregion

        #region Helper
        public GameObject GetLevelDifficultyHolder()
        {
            return m_LevelDifficultyHolder;
        }

        public Transform GetPanelAtSiblingIndex(int index)
        {
            if (m_PanelHolder == null || index < 0 || index >= m_PanelHolder.childCount)
                return null;

            return m_PanelHolder.GetChild(index);
        }

        public void ScrollRectOff()
        {
            m_ScrollRect.enabled = false;
        }

        public void ScrollRectOn()
        {
            m_ScrollRect.enabled = true;
        }


        public NotificationParentUI GetNotificationStaff()
        {
            return m_NotificationStaff;
        }

        public NotificationParentUI GetNotificationStations()
        {
            return m_NotificationStations;
        }

        public NotificationParentUI GetNotificationRevenue()
        {
            return m_NotificationRevenue;
        }

        public NotificationParentUI GetNotificationPatience()
        {
            return m_NotificationPatience;
        }
        #endregion
    }
}
