using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using NaughtyAttributes;
using DG.Tweening;
using Arc;
using Isometric.Data;
using Isometric.Reward;
using Isometric.Sound;
using System.Collections.Generic;
using UnityEngine.Events;
using Isometric.Environment;

namespace Isometric.UI
{
    public class GameplayUIManager : UIPopupBase
    {
        [SerializeField, Scene] string m_SceneName;
        [SerializeField] GameObject m_GameplayCanvas;
        [SerializeField] GameObject m_GoalCanvas;

        #region Gamplay Gaol Related
        [Serializable]
        private class GameplayGoalInfo
        {
            [Header("---UI---")]
            public PlayDoTweenSequence GameplayUIOpeningSequence;
            public PlayDoTweenSequence GameplayUIClosingSequence;
            
            [Header("---Target---")]
            public GameObject CoinTarget;
            public GameObject CustomerTarget;
            public float BarFillDuration = 0.3f;
            public Image BarFill;
            public TextMeshProUGUI TargetText;
            public RectTransform StarTargetMarkHolder;
            // public Animator StarAnimator;
            // public string StarEnableState;
            public GameObject StarTargetArrow;
            public GameObject StarTargetMarkOff;
            public GameObject StarTargetMarkOn;

            public RectTransform Key1TargetMarkHolder;
            // public Animator Key1Animator;
            // public string Key1EnableState;
            public GameObject Key1TargetMarkOff;
            public GameObject Key1TargetMarkOn;
            public RectTransform Key2TargetMarkHolder;
            // public Animator Key2Animator;
            // public string Key2EnableState;
            public GameObject Key2TargetMarkOff;
            public GameObject Key2TargetMarkOn;

            [Space]
            public UnityEvent<MainServiceController> OnStarCollected;
            public UnityEvent<MainServiceController> OnKey1Collected;
            public UnityEvent<MainServiceController> OnKey2Collected;

            [Space]
            [ReadOnly, AllowNesting] public bool HasStarCollected;
            [ReadOnly, AllowNesting] public bool HasKey1Collected;
            [ReadOnly, AllowNesting] public bool HasKey2Collected;

            [Header("-Min fill gap between star, key1 and key2")]
            public bool UseMinRatioGap;
            [AllowNesting, NaughtyAttributes.ShowIf(nameof(UseMinRatioGap))]
            public float MinRatioGap = 0.12f;

            [HideInInspector] public float StarVisualRatio;
            [HideInInspector] public float Key1VisualRatio;

            [Header("---Constraint---")]
            public Image ConstraintFillBar;
            [Space]
            public GameObject TimeConstraintHolder;
            public TextMeshProUGUI TimeConstraintText;
            public float TimeConstraintFillBarAlarmingValue;
            public float TimeConstraintFillBarCriticalValue;
            public float TimeConstraintCriticalValue = 15f;

            [Space]
            public UnityEvent OnTimeConstraintNeutralValueReached;
            public UnityEvent OnTimeConstraintAlarmingValueReached;
            public UnityEvent OnTimeConstraintCriticalValueReached;
            public UnityEvent OnTimeConstraintZeroValueReached;

            [ReadOnly, AllowNesting] public bool HasReachedTimeConstraintAlarmingValue = false;
            [ReadOnly, AllowNesting] public bool HasReachedTimeConstraintCriticalValue = false;
            
            [Space]
            public AudioSource TimeConstraintHolderAudioSource;
            public AudioClip TimeConstraintCriticalValueAudioClip;

            [Space]
            public GameObject CustomerConstraintHolder;
            // public Animator CustomerConstraintHolderAnimator;
            // public string CustomerConstraintHolderActiveState, CustomerConstraintHolderInactiveState;
            public TextMeshProUGUI CustomerConstraintText;
            public float CustomerConstraintFillBarAlarmingValue;
            public float CustomerConstraintFillBarCriticalValue;
            public int TotalCustomersConstraint;
            public Image CustomerAvailableIcon;
            public Sprite CustomerAvailableSprite, CustomerUnavailableSprite;

            [Space]
            public UnityEvent OnCustomerConstraintNeutralValueReached;
            public UnityEvent OnCustomerConstraintAlarmingValueReached;
            public UnityEvent OnCustomerConstraintCriticalValueReached;
            public UnityEvent OnCustomerConstraintZeroValueReached;

            [ReadOnly, AllowNesting] public bool HasReachedCustomerConstraintAlarmingValue = false;
            [ReadOnly, AllowNesting] public bool HasReachedCustomerConstraintCriticalValue = false;

            [Space]
            public GameObject DontLostCustomerConstraintHolder;

            [Header("---Item (Target + Constrain animation)---")]
            public Transform CoinItemTarget;
            public Transform CoinItemEndPointTarget;
            public Transform CustomerItemTarget;
            public Transform CustomerItemEndPointTarget;
            public Transform TimeConstraintItemTarget;
            public Transform TimeConstraintItemEndPointTarget;
            public Transform CustomerConstraintItemTarget;
            public Transform CustomerConstraintItemEndPointTarget;
            public Transform DontLoseCustomerConstraintItemTarget;
            public Transform DontLoseCustomerConstraintItemEndPointTarget;

            [Header("---Weather Symbol---")]
            public GameObject WeatherSymbol;
        }

        [SerializeField] GameplayGoalInfo m_GameplayGoalInfo;
        #endregion

        #region Goal Popup Related

        [Serializable]
        private class GoalPopupInfo
        {
            public GameObject GoalPopup;
            public PlayDoTweenSequence GoalOpeningSequence;
            public PlayDoTweenSequence GoalClosingSequence;
            public ChildResizer m_GoalChildResizer;
            // public GameObject m_PlayButtonObj;
            // public GameObject m_CrossButtonObj;

            [Header("---Target Earn Coins---")]
            public GameObject CoinTargetHolder;
            public TextMeshProUGUI CoinTargetText;

            [Header("---Target Serve Customers---")]
            public GameObject CustomersTargetHolder;
            public TextMeshProUGUI CustomersTargetText;

            [Header("---Time Constraint---")]
            public GameObject TimeConstraintHolder;
            public TextMeshProUGUI TimeConstraintText;

            [Header("---Customer Constraint---")]
            public GameObject CustomerConstraintHolder;
            public TextMeshProUGUI CusomterConstraintText;

            [Header("---Do not Lose Cusomter Constraint---")]
            public GameObject DontLoseCustomerConstraintHolder;

            [Header("---Item (Target + Constrain animation)---")]
            public float ItemMoveDuration;
            public Ease ItemEase;
            public PathType ItemPathType;
            public Transform CoinItem;
            public List<Transform> CoinItemPath;
            public Transform CustomerItem;
            public List<Transform> CustomerItemPath;
            public Transform TimeItem;
            public List<Transform> TimeItemPath;
            public Transform CustomerConstraintItem;
            public List<Transform> CustomerConstraintItemPath;
            public Transform DontLoseCustomerConstraintItem;
            public List<Transform> DontLoseCustomerConstraintItemPath;
        }

        [SerializeField] GoalPopupInfo m_GoalPopupInfo;

        private Vector3 OrginalCoinTargetPostion;
        private Vector3 OrginalCustomerTargetPostion;
        private Vector3 OrginalTimeConstrainPostion;
        private Vector3 OrginalCustomerConstraintPostion;
        private Vector3 OrginalDoNotLoseCustomerConstraintPostion;
        #endregion


        private void OnEnable()
        {
            GlobalEventHolder.OnTargetValueUpdate += OnTargetValueUpdate;

            GlobalEventHolder.OnTimeConstraintValueUpdate += OnTimeConstraintValueUpdate;
            GlobalEventHolder.OnCustomerConstraintValueUpdate += OnCustomerConstraintValueUpdate;
        }

        private void OnDisable()
        {
            GlobalEventHolder.OnTargetValueUpdate -= OnTargetValueUpdate;

            GlobalEventHolder.OnTimeConstraintValueUpdate -= OnTimeConstraintValueUpdate;
            GlobalEventHolder.OnCustomerConstraintValueUpdate -= OnCustomerConstraintValueUpdate;
        }

        public override void Setup() {}


        public override void OpenPopup(Action onComplete)
        {
            m_GameplayCanvas.SetActive(true);
            m_GoalCanvas.SetActive(true);

            SoundManager.PlaySound(SoundType.PopupWhoosh);
            m_GoalPopupInfo.GoalPopup.SetActive(true);

            SetupGameplayGoal();
            SetupGoalPopup();

            m_GoalPopupInfo.GoalOpeningSequence.PlaySequence(() =>
            {
                onComplete?.Invoke();
            });
        }

        public override void ClosePopup(Action onComplete)
        {
            m_GameplayCanvas.SetActive(false);
            m_GoalCanvas.SetActive(false);
            onComplete?.Invoke();
        }

        private void SetupGameplayGoal()
        {
            DataLevel dataLevel = DataManager.GetCurrentDataLevel();
            
            m_GameplayGoalInfo.CoinTarget.SetActive(false);
            m_GameplayGoalInfo.CustomerTarget.SetActive(false);

            m_GameplayGoalInfo.StarTargetMarkOff.SetActive(true);
            m_GameplayGoalInfo.StarTargetMarkOn.SetActive(false);

            m_GameplayGoalInfo.Key1TargetMarkHolder.gameObject.SetActive(false);
            m_GameplayGoalInfo.Key2TargetMarkHolder.gameObject.SetActive(false);

            m_GameplayGoalInfo.TimeConstraintHolder.SetActive(false);
            m_GameplayGoalInfo.CustomerConstraintHolder.SetActive(false);
            m_GameplayGoalInfo.DontLostCustomerConstraintHolder.SetActive(false);
            

            if (dataLevel != null)
            {
                int targetValue = 0;
                if (dataLevel.LevelGoal.GoalType == LevelGoalType.CollectCoins)
                {
                    m_GameplayGoalInfo.CoinTarget.SetActive(true);
                    targetValue = dataLevel.LevelGoal.NumberCoinsToCollect;
                }
                else if (dataLevel.LevelGoal.GoalType == LevelGoalType.ServeCustomers)
                {
                    m_GameplayGoalInfo.CustomerTarget.SetActive(true);
                    targetValue = dataLevel.LevelGoal.NumberOfCustomersToServe;
                }

                foreach (var levelConstraintInfo in dataLevel.LevelConstraintInfos)
                {
                    if (levelConstraintInfo.ConstraintType == LevelConstraintType.TimeConstraint
                        && m_GameplayGoalInfo.TimeConstraintHolder.activeSelf == false)
                    {
                        m_GameplayGoalInfo.TimeConstraintHolder.SetActive(true);
                        m_GameplayGoalInfo.TimeConstraintText.text = levelConstraintInfo.TimeConstraints.FormatTimeMSS();
                    }
                    else if (levelConstraintInfo.ConstraintType == LevelConstraintType.NumberOfCustomers
                        && m_GameplayGoalInfo.CustomerConstraintHolder.activeSelf == false)
                    {
                        m_GameplayGoalInfo.CustomerConstraintHolder.SetActive(true);
                        m_GameplayGoalInfo.CustomerAvailableIcon.sprite = m_GameplayGoalInfo.CustomerAvailableSprite;
                        m_GameplayGoalInfo.TotalCustomersConstraint = levelConstraintInfo.NumberOfCustomers;
                        m_GameplayGoalInfo.CustomerConstraintText.text = levelConstraintInfo.NumberOfCustomers.FormatNumberMB();
                        // m_GameplayGoalInfo.CustomerConstraintHolderAnimator.SetTrigger(m_GameplayGoalInfo.CustomerConstraintHolderActiveState);
                    }
                    else if (levelConstraintInfo.ConstraintType == LevelConstraintType.DoNotLoseCustomer
                        && m_GameplayGoalInfo.DontLostCustomerConstraintHolder.activeSelf == false)
                    {
                        m_GameplayGoalInfo.DontLostCustomerConstraintHolder.SetActive(true);
                    }
                }
                m_GameplayGoalInfo.ConstraintFillBar.fillAmount = 1;
                // m_GameplayGoalInfo.ConstraintFillBar.color = m_GameplayGoalInfo.TimeConstraintFillBarNormalColor;

                if (KeyRewardManager.IsUsingKeyReward())
                {
                    int firstStarTarget = dataLevel.Key1TargetValue;
                    int secondStarTarget = dataLevel.Key2TargetValue;

                    float minRatioGap = m_GameplayGoalInfo.MinRatioGap; // 18% of the bar width minimum between icons

                    float rawStarRatio = (float)targetValue / secondStarTarget;
                    float rawKey1Ratio = (float)firstStarTarget / secondStarTarget;

                    if (m_GameplayGoalInfo.UseMinRatioGap)
                    {
                        // Assuming targetValue <= firstStarTarget <= secondStarTarget:
                        float clampedKey1Ratio = Mathf.Min(rawKey1Ratio, 1f - minRatioGap);
                        float clampedStarRatio = Mathf.Min(rawStarRatio, clampedKey1Ratio - minRatioGap);
                        clampedStarRatio = Mathf.Max(0.1f, clampedStarRatio); // Keep away from 0

                        m_GameplayGoalInfo.StarVisualRatio = clampedStarRatio;
                        m_GameplayGoalInfo.Key1VisualRatio = clampedKey1Ratio;

                        m_GameplayGoalInfo.BarFill.fillAmount = clampedStarRatio;
                        m_GameplayGoalInfo.StarTargetMarkHolder.anchoredPosition = GlobalFunctions.GetImageFillEndLocalPosition(m_GameplayGoalInfo.BarFill);

                        m_GameplayGoalInfo.BarFill.fillAmount = clampedKey1Ratio;
                        m_GameplayGoalInfo.Key1TargetMarkHolder.anchoredPosition = GlobalFunctions.GetImageFillEndLocalPosition(m_GameplayGoalInfo.BarFill);

                    }
                    else
                    {
                        m_GameplayGoalInfo.BarFill.fillAmount = rawStarRatio;
                        m_GameplayGoalInfo.StarTargetMarkHolder.anchoredPosition = GlobalFunctions.GetImageFillEndLocalPosition(m_GameplayGoalInfo.BarFill);

                        m_GameplayGoalInfo.BarFill.fillAmount = rawKey1Ratio;
                        m_GameplayGoalInfo.Key1TargetMarkHolder.anchoredPosition = GlobalFunctions.GetImageFillEndLocalPosition(m_GameplayGoalInfo.BarFill);
                    }


                    /* m_GameplayGoalInfo.BarFill.fillAmount = ((float)targetValue / (float)secondStarTarget);
                    m_GameplayGoalInfo.StarTargetMarkHolder.anchoredPosition = GlobalFunctions.GetImageFillEndLocalPosition(m_GameplayGoalInfo.BarFill);


                    m_GameplayGoalInfo.BarFill.fillAmount = ((float)firstStarTarget / (float)secondStarTarget);
                    m_GameplayGoalInfo.Key1TargetMarkHolder.anchoredPosition = GlobalFunctions.GetImageFillEndLocalPosition(m_GameplayGoalInfo.BarFill); */


                    m_GameplayGoalInfo.Key1TargetMarkHolder.gameObject.SetActive(true);
                    m_GameplayGoalInfo.Key1TargetMarkOn.SetActive(false);
                    m_GameplayGoalInfo.Key1TargetMarkOff.SetActive(true);

                    m_GameplayGoalInfo.Key2TargetMarkHolder.gameObject.SetActive(true);
                    m_GameplayGoalInfo.Key2TargetMarkOn.SetActive(false);
                    m_GameplayGoalInfo.Key2TargetMarkOff.SetActive(true);
                }
                else
                {
                    m_GameplayGoalInfo.StarTargetArrow.SetActive(false);
                    m_GameplayGoalInfo.StarTargetMarkHolder.anchoredPosition = m_GameplayGoalInfo.Key2TargetMarkHolder.anchoredPosition;
                }

                m_GameplayGoalInfo.BarFill.fillAmount = 0;
                m_GameplayGoalInfo.TargetText.text = "0";

                m_GameplayGoalInfo.HasReachedTimeConstraintAlarmingValue = false;
                m_GameplayGoalInfo.HasReachedTimeConstraintCriticalValue = false;
                m_GameplayGoalInfo.HasReachedCustomerConstraintAlarmingValue = false;
                m_GameplayGoalInfo.HasReachedCustomerConstraintCriticalValue = false;

                m_GameplayGoalInfo.HasStarCollected = false;
                m_GameplayGoalInfo.HasKey1Collected = false;
                m_GameplayGoalInfo.HasKey2Collected = false;
            }

        }

        private void SetupGoalPopup()
        {
            DataLevel dataLevel = DataManager.GetCurrentDataLevel();

            // m_GoalPopupInfo.m_PlayButtonObj.SetActive(true);
            // m_GoalPopupInfo.m_CrossButtonObj.SetActive(false);
            m_GoalPopupInfo.CoinTargetHolder.SetActive(false);
            m_GoalPopupInfo.CustomersTargetHolder.SetActive(false);
            m_GoalPopupInfo.TimeConstraintHolder.SetActive(false);
            m_GoalPopupInfo.CustomerConstraintHolder.SetActive(false);
            m_GoalPopupInfo.DontLoseCustomerConstraintHolder.SetActive(false);

            if (dataLevel != null)
            {
                if (dataLevel.LevelGoal.GoalType == LevelGoalType.CollectCoins)
                {
                    m_GoalPopupInfo.CoinTargetHolder.SetActive(true);
                    m_GoalPopupInfo.CoinTargetText.text = dataLevel.LevelGoal.NumberCoinsToCollect.FormatNumberMB();
                }
                else if (dataLevel.LevelGoal.GoalType == LevelGoalType.ServeCustomers)
                {
                    m_GoalPopupInfo.CustomersTargetHolder.SetActive(true);
                    m_GoalPopupInfo.CustomersTargetText.text = dataLevel.LevelGoal.NumberOfCustomersToServe.FormatNumberMB();
                }

                foreach (var levelConstraintInfo in dataLevel.LevelConstraintInfos)
                {
                    if (levelConstraintInfo.ConstraintType == LevelConstraintType.TimeConstraint
                        && m_GoalPopupInfo.TimeConstraintHolder.activeSelf == false)
                    {
                        m_GoalPopupInfo.TimeConstraintHolder.SetActive(true);
                        m_GoalPopupInfo.TimeConstraintText.text = levelConstraintInfo.TimeConstraints.FormatTimeMSS();
                    }
                    else if (levelConstraintInfo.ConstraintType == LevelConstraintType.NumberOfCustomers
                        && m_GoalPopupInfo.CustomerConstraintHolder.activeSelf == false)
                    {
                        m_GoalPopupInfo.CustomerConstraintHolder.SetActive(true);
                        m_GoalPopupInfo.CusomterConstraintText.text = levelConstraintInfo.NumberOfCustomers.FormatNumberMB();
                    }
                    else if (levelConstraintInfo.ConstraintType == LevelConstraintType.DoNotLoseCustomer
                        && m_GoalPopupInfo.DontLoseCustomerConstraintHolder.activeSelf == false)
                    {
                        m_GoalPopupInfo.DontLoseCustomerConstraintHolder.SetActive(true);
                    }
                }

                m_GameplayGoalInfo.CoinItemTarget.gameObject.SetActive(false);
                m_GameplayGoalInfo.CustomerItemTarget.gameObject.SetActive(false);
                m_GameplayGoalInfo.CustomerConstraintItemTarget.gameObject.SetActive(false);
                m_GameplayGoalInfo.TimeConstraintItemTarget.gameObject.SetActive(false);
                m_GameplayGoalInfo.DontLoseCustomerConstraintItemTarget.gameObject.SetActive(false);

                OrginalCoinTargetPostion = m_GoalPopupInfo.CoinItem.position;
                OrginalCustomerTargetPostion = m_GoalPopupInfo.CustomerItem.position;
                OrginalTimeConstrainPostion= m_GoalPopupInfo.TimeItem.position;
                OrginalCustomerConstraintPostion = m_GoalPopupInfo.CustomerConstraintItem.position;
                OrginalDoNotLoseCustomerConstraintPostion = m_GoalPopupInfo.DontLoseCustomerConstraintItem.position;

                m_GoalPopupInfo.m_GoalChildResizer.Resize();
            }
        }

        public void CloseGoalPopup(Action onComplete)
        {
            Sequence itemMoveSequence = DOTween.Sequence();
            DataLevel dataLevel = DataManager.GetCurrentDataLevel();
            itemMoveSequence.SetUpdate(true);

            /*m_GoalPopupInfo.CoinItem.position = OrginalCoinTargetPostion;
            m_GoalPopupInfo.CustomerItem.position = OrginalCustomerTargetPostion;
            m_GoalPopupInfo.TimeItem.position = OrginalTimeConstrainPostion;
            m_GoalPopupInfo.CustomerConstraintItem.position = OrginalCustomerConstraintPostion;
            m_GoalPopupInfo.DontLoseCustomerConstraintItem.position = OrginalDoNotLoseCustomerConstraintPostion;*/

            if (dataLevel.LevelGoal.GoalType == LevelGoalType.CollectCoins)
            {
                itemMoveSequence.Insert(0,
                 m_GoalPopupInfo.CoinItem.DOPath(GetPath(m_GoalPopupInfo.CoinItem, m_GoalPopupInfo.CoinItemPath, m_GameplayGoalInfo.CoinItemEndPointTarget), m_GoalPopupInfo.ItemMoveDuration, m_GoalPopupInfo.ItemPathType).SetEase(m_GoalPopupInfo.ItemEase)
                );
            }
            else if (dataLevel.LevelGoal.GoalType == LevelGoalType.ServeCustomers)
            {
                itemMoveSequence.Insert(0,
                    m_GoalPopupInfo.CustomerItem.DOPath(GetPath(m_GoalPopupInfo.CustomerItem, m_GoalPopupInfo.CustomerItemPath, m_GameplayGoalInfo.CustomerItemEndPointTarget), m_GoalPopupInfo.ItemMoveDuration, m_GoalPopupInfo.ItemPathType).SetEase(m_GoalPopupInfo.ItemEase)
                );
            }

            List<LevelConstraintType> handled = new List<LevelConstraintType>();
            foreach (var levelConstraintInfo in dataLevel.LevelConstraintInfos)
            {
                if (levelConstraintInfo.ConstraintType == LevelConstraintType.TimeConstraint
                    && !handled.Contains(LevelConstraintType.TimeConstraint))
                {
                    handled.Add(LevelConstraintType.TimeConstraint);
                    itemMoveSequence.Insert(0,
                        m_GoalPopupInfo.TimeItem.DOPath(GetPath(m_GoalPopupInfo.TimeItem, m_GoalPopupInfo.TimeItemPath, m_GameplayGoalInfo.TimeConstraintItemEndPointTarget), m_GoalPopupInfo.ItemMoveDuration, m_GoalPopupInfo.ItemPathType).SetEase(m_GoalPopupInfo.ItemEase)
                    );
                }
                else if (levelConstraintInfo.ConstraintType == LevelConstraintType.NumberOfCustomers
                    && !handled.Contains(LevelConstraintType.NumberOfCustomers))
                {
                    handled.Add(LevelConstraintType.NumberOfCustomers);
                    itemMoveSequence.Insert(0,
                        m_GoalPopupInfo.CustomerConstraintItem.DOPath(GetPath(m_GoalPopupInfo.CustomerConstraintItem, m_GoalPopupInfo.CustomerConstraintItemPath, m_GameplayGoalInfo.CustomerConstraintItemEndPointTarget), m_GoalPopupInfo.ItemMoveDuration, m_GoalPopupInfo.ItemPathType).SetEase(m_GoalPopupInfo.ItemEase)
                    );
                }
                else if (levelConstraintInfo.ConstraintType == LevelConstraintType.DoNotLoseCustomer
                    && !handled.Contains(LevelConstraintType.DoNotLoseCustomer))
                {
                    handled.Add(LevelConstraintType.DoNotLoseCustomer);
                    itemMoveSequence.Insert(0,
                        m_GoalPopupInfo.DontLoseCustomerConstraintItem.DOPath(GetPath(m_GoalPopupInfo.DontLoseCustomerConstraintItem, m_GoalPopupInfo.DontLoseCustomerConstraintItemPath, m_GameplayGoalInfo.DontLoseCustomerConstraintItemEndPointTarget), m_GoalPopupInfo.ItemMoveDuration, m_GoalPopupInfo.ItemPathType).SetEase(m_GoalPopupInfo.ItemEase)
                    );
                }
            }

            itemMoveSequence.OnComplete(() =>
            {
                SoundManager.PlaySound(SoundType.SmallWin);

                m_GoalPopupInfo.CoinItem.gameObject.SetActive(false);
                m_GoalPopupInfo.CustomerItem.gameObject.SetActive(false);
                m_GoalPopupInfo.TimeItem.gameObject.SetActive(false);
                m_GoalPopupInfo.CustomerConstraintItem.gameObject.SetActive(false);
                m_GoalPopupInfo.DontLoseCustomerConstraintItem.gameObject.SetActive(false);

                if (dataLevel.LevelGoal.GoalType == LevelGoalType.CollectCoins)
                {
                    m_GameplayGoalInfo.CoinItemTarget.gameObject.SetActive(true);
                }
                else if (dataLevel.LevelGoal.GoalType == LevelGoalType.ServeCustomers)
                {
                    m_GameplayGoalInfo.CustomerItemTarget.gameObject.SetActive(true);
                }

                handled.Clear();
                foreach (var levelConstraintInfo in dataLevel.LevelConstraintInfos)
                {
                    if (levelConstraintInfo.ConstraintType == LevelConstraintType.TimeConstraint
                        && !handled.Contains(LevelConstraintType.TimeConstraint))
                    {
                        handled.Add(LevelConstraintType.TimeConstraint);
                        m_GameplayGoalInfo.TimeConstraintItemTarget.gameObject.SetActive(true);
                    }
                    else if (levelConstraintInfo.ConstraintType == LevelConstraintType.NumberOfCustomers
                        && !handled.Contains(LevelConstraintType.NumberOfCustomers))
                    {
                        handled.Add(LevelConstraintType.NumberOfCustomers);
                        m_GameplayGoalInfo.CustomerConstraintItemTarget.gameObject.SetActive(true);
                    }
                    else if (levelConstraintInfo.ConstraintType == LevelConstraintType.DoNotLoseCustomer
                        && !handled.Contains(LevelConstraintType.DoNotLoseCustomer))
                    {
                        handled.Add(LevelConstraintType.DoNotLoseCustomer);
                        m_GameplayGoalInfo.DontLoseCustomerConstraintItemTarget.gameObject.SetActive(true);
                    }
                }

                SoundManager.PlaySound(SoundType.PopupWhoosh);
                m_GoalPopupInfo.GoalClosingSequence.PlaySequence(() =>
                {
                    m_GoalPopupInfo.GoalPopup.SetActive(false);
                    m_GoalCanvas.SetActive(false);
                    onComplete?.Invoke();
                });
            });
        }

        /* public void CloseGoalPopup(Action onComplete)
        {
            SoundManager.PlaySound(SoundType.PopupWhoosh);
            m_GoalPopupInfo.GoalClosingSequence.PlaySequence(() =>
            {
                m_GoalPopupInfo.GoalPopup.SetActive(false);
                m_GoalCanvas.SetActive(false);
                onComplete?.Invoke();
            });
        } */

        public void OpenGameplayUI(Action onStart, Action onComplete)
        {
            if (!m_GameplayCanvas.activeSelf)
            {
                m_GameplayCanvas.SetActive(true);
                m_GameplayGoalInfo.GameplayUIOpeningSequence.PlaySequence(onStart, () =>
                {
                    // m_GameplayGoalInfo.CustomerConstraintHolderAnimator.SetTrigger(m_GameplayGoalInfo.CustomerConstraintHolderActiveState);
                    onComplete?.Invoke();
                });
            }
            else
            {
                onComplete?.Invoke();
            }
        }

        public void CloseGameplayUI(Action onStart, Action onComplete)
        {
            m_GameplayGoalInfo.GameplayUIClosingSequence.PlaySequence(onStart, () =>
            {
                m_GameplayCanvas.SetActive(false);
                onComplete?.Invoke();
            });
        }

        public void OnStartGameplay()
        {
            UIManager.StartGame();
        }

        #region Goal Related
        private void OnTargetValueUpdate(int currentValue, int targetValue, MainServiceController targetMainServiceController)
        {
            m_GameplayGoalInfo.TargetText.text = currentValue.ToString();

            if (!KeyRewardManager.IsUsingKeyReward())
            { 
                float fill = (float)currentValue / (float)targetValue;
                if (m_GameplayGoalInfo.BarFill.fillAmount < 1)
                {
                    m_GameplayGoalInfo.BarFill.DOKill();
                    m_GameplayGoalInfo.BarFill.DOFillAmount(fill, m_GameplayGoalInfo.BarFillDuration);
                }
            }   

            if (currentValue >= targetValue && !m_GameplayGoalInfo.HasStarCollected)
            {
                m_GameplayGoalInfo.HasStarCollected = true;
                m_GameplayGoalInfo.OnStarCollected?.Invoke(targetMainServiceController);
                /* m_GameplayGoalInfo.StarTargetMarkOn.SetActive(true);
                m_GameplayGoalInfo.StarAnimator.SetTrigger(m_GameplayGoalInfo.StarEnableState);
                SoundManager.PlaySound(SoundType.GameplayStarAchieved); */
            }

            if (KeyRewardManager.IsUsingKeyReward())
            {
                int key1TargetValue = LevelManager.GetTargetKey1Value();
                int key2TargetValue = LevelManager.GetTargetKey2Value();

                float fill = (float)currentValue / (float)key2TargetValue;
                
                if (m_GameplayGoalInfo.UseMinRatioGap)
                {
                    if (currentValue <= targetValue)
                    {
                        float t = Mathf.InverseLerp(0, targetValue, currentValue);
                        fill = Mathf.Lerp(0f, m_GameplayGoalInfo.StarVisualRatio, t);
                    }
                    else if (currentValue <= key1TargetValue)
                    {
                        float t = Mathf.InverseLerp(targetValue, key1TargetValue, currentValue);
                        fill = Mathf.Lerp(m_GameplayGoalInfo.StarVisualRatio, m_GameplayGoalInfo.Key1VisualRatio, t);
                    }
                    else
                    {
                        float t = Mathf.InverseLerp(key1TargetValue, key2TargetValue, currentValue);
                        fill = Mathf.Lerp(m_GameplayGoalInfo.Key1VisualRatio, 1f, t);
                    }
                }

                if (m_GameplayGoalInfo.BarFill.fillAmount < 1)
                {
                    m_GameplayGoalInfo.BarFill.DOKill();
                    m_GameplayGoalInfo.BarFill.DOFillAmount(fill, m_GameplayGoalInfo.BarFillDuration);
                }

                if (key1TargetValue <= currentValue && !m_GameplayGoalInfo.HasKey1Collected)
                {
                    m_GameplayGoalInfo.HasKey1Collected = true;
                    m_GameplayGoalInfo.OnKey1Collected?.Invoke(targetMainServiceController);
                    /* m_GameplayGoalInfo.Key1TargetMarkOn.SetActive(true);
                    m_GameplayGoalInfo.Key1Animator.SetTrigger(m_GameplayGoalInfo.Key1EnableState); */
                }

                if (key2TargetValue <= currentValue && !m_GameplayGoalInfo.HasKey2Collected)
                {
                    m_GameplayGoalInfo.HasKey2Collected = true;
                    m_GameplayGoalInfo.OnKey2Collected?.Invoke(targetMainServiceController);
                    /* m_GameplayGoalInfo.Key2TargetMarkOn.SetActive(true);
                    m_GameplayGoalInfo.Key2Animator.SetTrigger(m_GameplayGoalInfo.Key2EnableState); */
                }
            }
        }
        #endregion

        #region Constraint Related
        private void OnTimeConstraintValueUpdate(float timeConstraintCurrentValue, int timeConstraintValue)
        {
            float fillAmount = timeConstraintCurrentValue / (float) timeConstraintValue;

            if (timeConstraintCurrentValue <= m_GameplayGoalInfo.TimeConstraintCriticalValue/* fillAmount < m_GameplayGoalInfo.TimeConstraintFillBarCriticalValue */)     // CRITICAL
            {
                if (!m_GameplayGoalInfo.HasReachedTimeConstraintCriticalValue)
                {
                    m_GameplayGoalInfo.HasReachedTimeConstraintAlarmingValue = false;
                    m_GameplayGoalInfo.HasReachedTimeConstraintCriticalValue = true;
                    m_GameplayGoalInfo.OnTimeConstraintCriticalValueReached?.Invoke();
                }
                // m_GameplayGoalInfo.ConstraintFillBar.DOColor(m_GameplayGoalInfo.TimeConstraintFillBarCriticalColor, m_GameplayGoalInfo.ColorChangeDuration);
                if(m_GameplayGoalInfo.TimeConstraintHolderAudioSource != null)
                {
                    AudioSource audioSource = m_GameplayGoalInfo.TimeConstraintHolderAudioSource;
                    if (!audioSource.isPlaying)
                    {
                        audioSource.clip = m_GameplayGoalInfo.TimeConstraintCriticalValueAudioClip;
                        audioSource.Play();
                    }
                    else if(audioSource.clip != m_GameplayGoalInfo.TimeConstraintCriticalValueAudioClip)
                    {
                        audioSource.Stop();
                        audioSource.clip = m_GameplayGoalInfo.TimeConstraintCriticalValueAudioClip;
                        audioSource.Play();
                    }
                }
            }
            else if (fillAmount < m_GameplayGoalInfo.TimeConstraintFillBarAlarmingValue)    // ALARMING
            {
                if (!m_GameplayGoalInfo.HasReachedTimeConstraintAlarmingValue)
                {
                    AudioSource audioSource = m_GameplayGoalInfo.TimeConstraintHolderAudioSource;
                    if (audioSource.isPlaying)
                    {
                        audioSource.Stop();
                    }

                    m_GameplayGoalInfo.HasReachedTimeConstraintCriticalValue = false;
                    m_GameplayGoalInfo.HasReachedTimeConstraintAlarmingValue = true;
                    m_GameplayGoalInfo.OnTimeConstraintAlarmingValueReached?.Invoke();
                }
                // m_GameplayGoalInfo.TimeConstraintFillBar.DOColor(m_GameplayGoalInfo.TimeConstraintFillBarAlarmingColor, m_GameplayGoalInfo.ColorChangeDuration);
            }
            else    // NEUTRAL
            {
                if (m_GameplayGoalInfo.HasReachedTimeConstraintCriticalValue || m_GameplayGoalInfo.HasReachedTimeConstraintAlarmingValue)
                {
                    AudioSource audioSource = m_GameplayGoalInfo.TimeConstraintHolderAudioSource;
                    if (audioSource.isPlaying)
                    {
                        audioSource.Stop();
                    }

                    m_GameplayGoalInfo.HasReachedTimeConstraintCriticalValue = false;
                    m_GameplayGoalInfo.HasReachedTimeConstraintAlarmingValue = false;
                    m_GameplayGoalInfo.OnTimeConstraintNeutralValueReached?.Invoke();
                }
            }

            if(timeConstraintCurrentValue <= 0)
            {
                m_GameplayGoalInfo.HasReachedTimeConstraintCriticalValue = false;
                m_GameplayGoalInfo.HasReachedTimeConstraintAlarmingValue = false;
                m_GameplayGoalInfo.OnTimeConstraintZeroValueReached?.Invoke();
            }

            m_GameplayGoalInfo.ConstraintFillBar.fillAmount = fillAmount;
            
            int timeConstraint = Mathf.RoundToInt(timeConstraintCurrentValue);
            m_GameplayGoalInfo.TimeConstraintText.text = timeConstraint.FormatTimeMSS();
        }

        private void OnCustomerConstraintValueUpdate(int customerConstraintValue)
        {
            float fillAmount = customerConstraintValue / (float) m_GameplayGoalInfo.TotalCustomersConstraint;
            m_GameplayGoalInfo.ConstraintFillBar.fillAmount = fillAmount;
            m_GameplayGoalInfo.CustomerConstraintText.text = customerConstraintValue.ToString();
           
            if (fillAmount < m_GameplayGoalInfo.CustomerConstraintFillBarCriticalValue)     // CRITICAL
            {
                if (!m_GameplayGoalInfo.HasReachedCustomerConstraintCriticalValue)
                {
                    m_GameplayGoalInfo.HasReachedCustomerConstraintAlarmingValue = false;
                    m_GameplayGoalInfo.HasReachedCustomerConstraintCriticalValue = true;
                    m_GameplayGoalInfo.OnCustomerConstraintCriticalValueReached?.Invoke();
                }
            }
            else if (fillAmount < m_GameplayGoalInfo.CustomerConstraintFillBarAlarmingValue)    // ALARMING
            {
                if (!m_GameplayGoalInfo.HasReachedCustomerConstraintAlarmingValue)
                {
                    m_GameplayGoalInfo.HasReachedCustomerConstraintCriticalValue = false;
                    m_GameplayGoalInfo.HasReachedCustomerConstraintAlarmingValue = true;
                    m_GameplayGoalInfo.OnCustomerConstraintAlarmingValueReached?.Invoke();
                }
            }
            else    // NEUTRAL
            {
                if (m_GameplayGoalInfo.HasReachedCustomerConstraintCriticalValue || m_GameplayGoalInfo.HasReachedCustomerConstraintAlarmingValue)
                {
                    m_GameplayGoalInfo.HasReachedCustomerConstraintCriticalValue = false;
                    m_GameplayGoalInfo.HasReachedCustomerConstraintAlarmingValue = false;
                    m_GameplayGoalInfo.OnCustomerConstraintNeutralValueReached?.Invoke();
                }
            }
            
            if(customerConstraintValue == 0)
            {
                m_GameplayGoalInfo.HasReachedCustomerConstraintCriticalValue = false;
                m_GameplayGoalInfo.HasReachedCustomerConstraintAlarmingValue = false;
                m_GameplayGoalInfo.CustomerAvailableIcon.sprite = m_GameplayGoalInfo.CustomerUnavailableSprite;
                m_GameplayGoalInfo.OnCustomerConstraintZeroValueReached?.Invoke();
            }
        }
        #endregion

        public void SetActiveWeatherSymbol(bool value)
        {
            m_GameplayGoalInfo.WeatherSymbol.SetActive(value);
        }


        public void OnStopPlayerTasks()
        {
            GlobalEventHolder.OnCurrentTaskTargetCancle?.Invoke();
            // GlobalEventHolder.OnCurrentTaskTargetCancleImmediately?.Invoke();
        }

        public void OnRestartButton()
        {
            DOTween.KillAll();
            CoroutineManager.StopAllCoroutine();
            SceneManager.LoadScene(m_SceneName);
        }

        public Vector3[] GetPath(Transform startPoint, List<Transform> path, Transform endPoint)
        {
            List<Vector3> result = new();

            //result.Add(new Vector3(startPoint.position.x, startPoint.position.y, 0));

            foreach (Transform point in path)
            {
                result.Add(new Vector3(point.position.x, point.position.y, 0));
            }

            result.Add(new Vector3(endPoint.position.x, endPoint.position.y, 0));

            return result.ToArray();
        }
    }
}
