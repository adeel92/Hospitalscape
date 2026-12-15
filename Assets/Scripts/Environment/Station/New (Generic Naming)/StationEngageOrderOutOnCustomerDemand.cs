using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using NaughtyAttributes;
using Isometric.Data;
using Isometric.TaskSystem;
using Isometric.PathSystem;
using Isometric.Cam;
using Isometric.UI;
using Isometric.Customer;
using System;
using Isometric.Player;
using CustomVibrations;

namespace Isometric.Environment
{
    public class StationEngageOrderOutOnCustomerDemand : MonoBehaviour
    {
        //---Setup---
        const string MetaSetupFoldOut = "---Setup---";
        [SerializeField, Foldout(MetaSetupFoldOut), Expandable] DataStation m_Data;
        [SerializeField, Foldout(MetaSetupFoldOut)] TaskTrigger m_TaskTrigger;
        [SerializeField, Foldout(MetaSetupFoldOut)] Transform m_TaskNumberGridTransform;
        [SerializeField, Foldout(MetaSetupFoldOut)] List<DataConsumable> m_OrderTypes;
        [SerializeField, Foldout(MetaSetupFoldOut)] List<MainServiceController> m_MainServiceControllers = new();
        [SerializeField, Foldout(MetaSetupFoldOut)] PathDirection m_EngageDirection;

        //---Menu Calls---
        const string MetaMenuCallsFoldOut = "---Menu Calls---";
        [Header("-Station is locked"), Foldout(MetaMenuCallsFoldOut)]
        public UnityEvent OnIsLockedMenu;
        [Header("-Station is unlocked (Not CALLED FIRST TIME)"), Foldout(MetaMenuCallsFoldOut)]
        public UnityEvent OnIsUnlockdMenu;
        /* [Header("-Unlocking for the first time")]
        [SerializeField, Foldout(MetaMenuCallsFoldOut)] Vector2 m_CameraFocusPosition;
        [SerializeField, Foldout(MetaMenuCallsFoldOut)] float m_CameraZoom;
        [SerializeField, Foldout(MetaMenuCallsFoldOut)] float m_CameraFocusDuration;
        [Foldout(MetaMenuCallsFoldOut)] public UnityEvent OnHasUnlockedMenu; */
        [Header("-Upgraded any of the properties"), Foldout(MetaMenuCallsFoldOut)]
        public UnityEvent OnHasUpgradedMenu;

        //---Gameplay Calls---
        private const string MetaGameplayCallsFoldOut = "---Gameplay Calls---";
        [Header("-Station is locked"), Foldout(MetaGameplayCallsFoldOut)]
        public UnityEvent OnIsLockedGameplay;
        [Header("-Station is unlocked"), Foldout(MetaGameplayCallsFoldOut)]
        public UnityEvent OnIsUnlockdGameplay;
        [Header("-Unlocking for the first time")]
        [SerializeField, Foldout(MetaGameplayCallsFoldOut)] Vector2 m_CameraFocusPosition;
        [SerializeField, Foldout(MetaGameplayCallsFoldOut)] float m_CameraZoom;
        [SerializeField, Foldout(MetaGameplayCallsFoldOut)] float m_CameraFocusDuration;
        [Foldout(MetaGameplayCallsFoldOut)] public UnityEvent OnHasUnlockedGameplay;
        [Header("-Upgraded any of the properties"), Foldout(MetaGameplayCallsFoldOut)]
        public UnityEvent OnHasUpgradedGameplay;

        //---Upgrade Properties---
        const string MetaUpgradePropertiesFoldOut = "---Upgrade Properties---";
        [SerializeField, Foldout(MetaUpgradePropertiesFoldOut)] float m_DurationProperty = 3;
        [SerializeField, Foldout(MetaUpgradePropertiesFoldOut)] int m_CostProperty = 3;
        [SerializeField, Foldout(MetaUpgradePropertiesFoldOut)] UnityEvent<int> OnDurationSetup;
        [SerializeField, Foldout(MetaUpgradePropertiesFoldOut)] UnityEvent<float> OnDurationStart;
        [SerializeField, Foldout(MetaUpgradePropertiesFoldOut)] UnityEvent OnDurationComplete;
        [SerializeField, Foldout(MetaUpgradePropertiesFoldOut)] UnityEvent OnInstantBoosterUse;
        private bool m_IsProcessing;

        public float DurationProperty => m_DurationProperty;
        public bool IsProcessing => m_IsProcessing;

        //---Engege---
        const string MetaEngegeFoldOut = "---Engege---";
        [SerializeField, Foldout(MetaEngegeFoldOut)] UnityEvent OnEngegeSuccesful;
        [SerializeField, Foldout(MetaEngegeFoldOut)] UnityEvent OnOrderOutSuccesful;

        //---Actions For Independent Animations---
        public Action OnDemandedCustomerAdded;
        public Action OnProcessStart;
        public Action OnProcessComplete;
        public Action OnInstantProcessComplete;

        [Space]
        [Tooltip("This delay can be updated independently by any accessible class to manage the whole task process in synchronization with animations created for this station.")]
        [SerializeField, ReadOnly] float m_DelayBeforeDurationStart;
        [Tooltip("This delay can be updated independently by any accessible class to manage the whole task process in synchronization with animations created for this station.")]
        [SerializeField, ReadOnly] float m_DelayBeforeOrderOut;
        [SerializeField] float m_DelayBeforeInstantServiceComplete = 0.05f;
        private Queue<DemandedCustomerInfo> m_DemandedCustomersQueue = new();
        private Coroutine m_TaskProcess;

        [ContextMenu("SetupForMenu")]
        public void SetupForMenu()
        {
            if (!m_Data.StationData.IsUnlocked)
            {
                OnIsLockedMenu?.Invoke();
            }
            else if (m_Data.StationData.IsUnlocked /* && !m_Data.StationData.HasJustUnlocked */)
            {
                OnIsUnlockdMenu?.Invoke();
            }

            /* if (m_Data.StationData.HasJustUnlocked)
            {
                CameraController.RegisterFocusCamera(m_CameraFocusPosition, m_CameraZoom, 1.4f, 
                () =>
                {
                    UIManager.UIInteractionOff();
                    UIManager.HideMenu(null);
                    CameraController.Interactability(false);
                }, 
                () =>
                {
                    OnHasUnlockedMenu?.Invoke();
                    CoroutineManager.LateAction(() =>
                    {
                        if (CameraController.NextFocusCamera() == false)
                        {
                            CameraController.SetupForMenu(() =>
                            {
                                UIManager.CheckNextUpdatable();
                            });
                        }

                    }, m_CameraFocusDuration);
                });
                m_Data.StationData.HasJustUnlocked = false;
                m_Data.Save();
            } */

            if (m_Data.StationData.HasUpgraded)
            {
                OnHasUpgradedMenu?.Invoke();
                m_Data.StationData.HasUpgraded = false;
                m_Data.Save();
            }
        }

        [ContextMenu("SetupForGameplay")]
        public void SetupForGameplay()
        {
            if (!m_Data.StationData.IsUnlocked)
            {
                OnIsLockedGameplay?.Invoke();
            }
            else if (m_Data.StationData.IsUnlocked && !m_Data.StationData.HasJustUnlocked)
            {
                OnIsUnlockdGameplay?.Invoke();
            }

            bool hasJustUnlocked = false;
            if (m_Data.StationData.HasJustUnlocked)
            {
                hasJustUnlocked = true;
                CameraController.RegisterFocusCamera(m_CameraFocusPosition, m_CameraZoom, 1.4f, 
                () =>
                {
                    UIManager.UIInteractionOff();
                    // GameManager.PauseGame();
                }, 
                () =>
                {
                    OnHasUnlockedGameplay?.Invoke();
                    CoroutineManager.LateAction(() =>
                    {
                        if (CameraController.NextFocusCamera() == false)
                        {
                            CameraController.SetupForGameplay(() =>
                            {
                                UIManager.CheckNextGameplayUpdatable();
                            });
                        }

                        ApplyUpgradeProperties();
                    }, m_CameraFocusDuration);
                });
                m_Data.StationData.HasJustUnlocked = false;
                m_Data.Save();
            }

            if (m_Data.StationData.HasUpgraded)
            {
                OnHasUpgradedGameplay?.Invoke();
                m_Data.StationData.HasUpgraded = false;
                m_Data.Save();
            }

            if (m_Data.StationData.IsUnlocked && !hasJustUnlocked)
                ApplyUpgradeProperties();
        }

        private void ApplyUpgradeProperties()
        {
            StationUpgrade upgradeDuration = m_Data.StationData.Upgrades.Find((x) => x.UpgradeType == PropertyUpgradeType.Duration);
            if (upgradeDuration != null)
            {
                m_DurationProperty = upgradeDuration.Upgrade[upgradeDuration.CurrentUpgradeIndex];
                OnDurationSetup?.Invoke(upgradeDuration.CurrentUpgradeIndex);
            }

            StationUpgrade upgradeCost = m_Data.StationData.Upgrades.Find((x) => x.UpgradeType == PropertyUpgradeType.Cost);
            if (upgradeCost != null)
            {
                m_CostProperty = Mathf.RoundToInt(upgradeCost.Upgrade[upgradeCost.CurrentUpgradeIndex]);
            }
        }

        private void OnEnable()
        {
            m_TaskTrigger.OnTaskStart += OnTaskStart;
            foreach(MainServiceController mainServiceController in m_MainServiceControllers)
            {
                mainServiceController.OnCustomerNewOrderBunchAsked += CheckDemandedCustomer;
            }
            GlobalEventHolder.OnInstanceOrderFillBooster += OnInstantOrderFill;
        }

        private void OnDisable()
        {
            m_TaskTrigger.OnTaskStart -= OnTaskStart;
            foreach(MainServiceController mainServiceController in m_MainServiceControllers)
            {
                mainServiceController.OnCustomerNewOrderBunchAsked -= CheckDemandedCustomer;
            }
            GlobalEventHolder.OnInstanceOrderFillBooster -= OnInstantOrderFill;
        }

        public void SetTaskProcessDelays(float delayBeforeDurationStart, float delayBeforeOrderOut)
        {
            m_DelayBeforeDurationStart = delayBeforeDurationStart;
            m_DelayBeforeOrderOut = delayBeforeOrderOut;
        }

        private void CheckDemandedCustomer(CustomerSalonController customer, CustomerFirstOrderInfo firstOrder, List<DataConsumable> orderItems)
        {
            foreach(DataConsumable order in orderItems)
            {
                if(m_OrderTypes.Contains(order))
                {
                    AddDemandedCustomer(customer, firstOrder, order);
                }
            }
        }

        private void AddDemandedCustomer(CustomerSalonController customer, CustomerFirstOrderInfo firstOrder, DataConsumable orderItem)
        {
            m_DemandedCustomersQueue.Enqueue(new DemandedCustomerInfo
            {
                CustomerController = customer,
                CustomerFirstOrderInfo  = firstOrder,
                CustomerOrderItem = orderItem
            });
            OnDemandedCustomerAdded?.Invoke();
        }
        private void RemoveDemandedCustomer()
        {
            m_DemandedCustomersQueue.Dequeue();
        }
        private void RemoveAllDemandedCustomers()
        {
            m_DemandedCustomersQueue.Clear();
        }

        private bool HasAnyDemandedCustomer()
        {
            return m_DemandedCustomersQueue.Count > 0;
        }
        public DemandedCustomerInfo GetFirstDemandedCustomer()
        {
            DemandedCustomerInfo firstDemandedCustomerInfo = null;
            if (HasAnyDemandedCustomer())
            {
                DemandedCustomerInfo demandedCustomerInfo = m_DemandedCustomersQueue.Peek();
                firstDemandedCustomerInfo = new DemandedCustomerInfo
                {
                    CustomerController = demandedCustomerInfo.CustomerController,
                    CustomerFirstOrderInfo = demandedCustomerInfo.CustomerFirstOrderInfo,
                    CustomerOrderItem = demandedCustomerInfo.CustomerOrderItem
                };
            }
            return firstDemandedCustomerInfo;
        }

        private void OnTaskStart(TaskTarget taskTarget)
        {
            if (taskTarget.TryGetComponent(out IEnvironmentInteractable interactable) && HasAnyDemandedCustomer())
            {
                DemandedCustomerInfo currentDemandedCustomerInfo = m_DemandedCustomersQueue.Peek();
                if (interactable.SendDataConsumable(currentDemandedCustomerInfo.CustomerOrderItem, m_CostProperty))
                {
                    m_TaskProcess = StartCoroutine(TaskProcess(interactable));
                    /* if(m_TaskNumberGridTransform != null && m_TaskNumberGridTransform.childCount > 0)
                    {
                        m_TaskNumberGridTransform.GetChild(0).gameObject.SetActive(false);
                    } */
                }
                else
                {
                    m_TaskTrigger.SendTaskResult(TaskResult.Failed);
                    PlayerManager.GetPlayerAtIndex(0).ShowOutOfCapacityHint();
                }
            }
            else
            {
                m_TaskTrigger.SendTaskResult(TaskResult.Failed);
                if (!HasAnyDemandedCustomer())
                {
                    GlobalEventHolder.OnHintByKey?.Invoke(Tutorial.HintKey.DiagnosisGenHasNoReport);
                    VibrationManager.Play(HapticType.TaskFailNormalHint);
                }
            }
        }

        private IEnumerator TaskProcess(IEnvironmentInteractable interactable)
        {
            m_TaskTrigger.SendTaskResult(TaskResult.Process);
            m_IsProcessing = true;
            interactable.EngageInteractable(m_EngageDirection);
            OnProcessStart?.Invoke();

            yield return new WaitForSeconds(m_DelayBeforeDurationStart);
            OnDurationStart?.Invoke(m_DurationProperty);
            OnEngegeSuccesful?.Invoke();
            
            yield return new WaitForSeconds(m_DurationProperty);
            OnDurationComplete?.Invoke();

            yield return new WaitForSeconds(m_DelayBeforeOrderOut);
            OnOrderOutSuccesful?.Invoke();
            RemoveDemandedCustomer();
            OnProcessComplete?.Invoke();
            m_IsProcessing = false;
            m_TaskTrigger.SendTaskResult(TaskResult.Success);
        }

        private void OnInstantOrderFill()
        {
            if (m_TaskProcess != null)
            {
                StopCoroutine(m_TaskProcess);
                m_TaskProcess = null;
            }
            StartCoroutine(CompleteProcessInstantly());
        }
        private IEnumerator CompleteProcessInstantly()
        {
            yield return new WaitForSeconds(m_DelayBeforeInstantServiceComplete);
            RemoveAllDemandedCustomers();
            m_TaskTrigger.SendTaskResult(TaskResult.Failed);
            m_IsProcessing = false;
            OnInstantProcessComplete?.Invoke();
            OnInstantBoosterUse?.Invoke();
        }

        public class DemandedCustomerInfo
        {
            public CustomerSalonController CustomerController;
            public CustomerFirstOrderInfo CustomerFirstOrderInfo;
            public DataConsumable CustomerOrderItem;
        }
    }
}
