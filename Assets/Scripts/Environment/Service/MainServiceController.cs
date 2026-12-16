using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using System;
using DG.Tweening;
using NaughtyAttributes;
using Isometric.TaskSystem;
using Isometric.PathSystem;
using Isometric.Data;
using Isometric.Worker;
using Isometric.Customer;
using CustomVibrations;
using Isometric.Sound;

namespace Isometric.Environment
{
    public class MainServiceController : MonoBehaviour
    {
        [Serializable]
        private class MainServiceAreaClothInfo
        {
            public DataConsumable OrderType;
            public Sprite MainServiceAreaClothSprite;
            public Sprite OrderSymbolSprite;
        }

        private class CurrentOrderInfo
        {
            public DataConsumable Order;
            public bool HasBeenServed;
            public Vector3 UIOrderPosition;
        }

        [Header("---Setup---")]
        [SerializeField, Expandable] DataSalonChair m_Data;
        public PathNode ServeNode => m_ServeNode;
        [SerializeField] PathNode m_ServeNode;
        public PathNode WorkerServeNode => m_WorkerServeNode;
        [SerializeField] PathNode m_WorkerServeNode;

        [SerializeField] TaskTrigger m_TaskTrigger;
        [SerializeField] bool m_UseStandingNode;
        [SerializeField, ShowIf(nameof(m_UseStandingNode))] PathNode m_StandingNode;
        [SerializeField, ShowIf(nameof(m_UseStandingNode))] float m_DelayBeforeStandingNodeOnSuccess = 1f;
        [SerializeField, ShowIf(nameof(m_UseStandingNode))] float m_DelayBeforeStandingNodeOnFailure = 1.35f;
        

        public UnityEvent OnIsLocked;
        [Header("-Unlocking for the first time")]
        public UnityEvent OnIsUnlocked;
        public UnityEvent OnHasJustUnlocked;

        public MainServiceCustomerHandler CustomerHandler => m_CustomerHandler;
        [SerializeField] MainServiceCustomerHandler m_CustomerHandler;
        [SerializeField] bool m_DoSetupCustomerHandlerOnHasJustUnlocked = true;
        [Space, SerializeField] SpriteFillController m_MainServiceCleanSpriteFillController;
        [SerializeField] SpriteFillController m_MainServiceDirtySpriteFillController;
        [SerializeField] float m_FillColorChangeDuration = 0.5f;
        [Space, SerializeField] SpriteRenderer m_MainServiceAreaCloth;
        [SerializeField] SpriteRenderer m_OrderSymbol;
        [SerializeField] List<MainServiceAreaClothInfo> m_MainServiceAreaClothsInfo;
        [SerializeField] PathDirection m_CleaningDirection;
        [SerializeField] Transform m_OrderPosition;
        [SerializeField] Transform m_WorkerPoint;
        [SerializeField] List<DataConsumable> m_ChairLeaveOrders;
        //private Transform m_CurrentHoldingOrder = null;

        [Header("---UI---")]
        [SerializeField] MainServiceCallWorkerUIController m_CallWorkerUIController;
        [SerializeField] MainServiceOrderUIController m_OrderUIController;
        [SerializeField] EnvironmentRevenuUIController m_RevenuUIController;

        [Header("---Parameters---")]
        [SerializeField] float m_CleaningDuration = 3;

        [Header("---Customer Sits---")]
        public UnityEvent OnCustomerSits;

        [Header("---Calls Worker---")]
        public UnityEvent OnCustomerCallsWorker;

        [Header("---Serve Start---")]
        public UnityEvent OnCustomerServeStart;

        [Header("---Next Order---")]
        public UnityEvent OnCustomerNextOrderShown;
        public Action<CustomerSalonController, CustomerFirstOrderInfo, List<DataConsumable>> OnCustomerNewOrderBunchAsked;

        [Header("---Order Served---")]
        public UnityEvent OnCustomerOrderServed;

        [Header("---Leave For Order---")]
        public UnityEvent OnCustomerLeaveForOrder;

        [Header("---Comes Back After Leave Order---")]
        public UnityEvent OnCustomerComesBackAfterLeaveOrder;

        [Header("---Customer Complete---")]
        public UnityEvent OnCustomerServeComplete;

        [Header("---Main Service Area Clean Start---")]
        public UnityEvent OnMainServiceAreaCleanStart;

        [Header("---Main Service Area Clean Complete---")]
        public UnityEvent OnMainServiceAreaCleanComplete;

        public Action<List<DataConsumable>> OnOrderItemsDelivered;

        private WorkerController m_CurrentWorkerServing = null;

        private int m_OrderIndexNumber = 0;
        [SerializeField, ReadOnly] bool m_IsCustomerWaitingToBeServed = false;
        private bool m_IsPlayerOrdersLocked = false;
        private bool m_IsCustomerSitting = false;
        [SerializeField, ReadOnly] bool m_IsSalonChairDirty = false;
        [HideInInspector] public bool m_IsSalonChairBeingCleaned = false;

        private bool m_IsCustomerVIP = false;
        private int m_PerOrderTipVIP = 0;
        private int m_LastTipVIP = 0;

        private int m_TotalCurrentOrders = 0;
        private float m_WorkerServingDuration = 0;

        private int m_TotalRevenue = 0;

        [SerializeField, ReadOnly] List<CurrentOrderInfo> m_CurrentOrdersInfo;
        [SerializeField, ReadOnly] List<DataConsumable> m_CurrentOrderItems;

        [SerializeField, ReadOnly]
        private float m_WaitDuration = 0;

        private float m_BaseWorkerServeFill = 0.2f;

        public void SetupForMenu()
        {
            if (!m_Data.SalonChairData.IsUnlocked)
            {
                OnIsLocked?.Invoke();
            }
            else if (m_Data.SalonChairData.IsUnlocked && !m_Data.SalonChairData.HasJustUnlocked)
            {
                OnIsUnlocked?.Invoke();
            }

            if (m_Data.SalonChairData.HasJustUnlocked)
            {
                OnHasJustUnlocked?.Invoke();
                m_Data.SalonChairData.HasJustUnlocked = false;
                m_Data.Save();
            }

            m_MainServiceCleanSpriteFillController.SetFillAmount(0);
            m_CallWorkerUIController.Setup(this);
            m_IsPlayerOrdersLocked = false;

            m_TotalRevenue = 0;
        }

        public void SetupForGameplay()
        {
            if (!m_Data.SalonChairData.IsUnlocked)
            {
                OnIsLocked?.Invoke();
            }
            else if (m_Data.SalonChairData.IsUnlocked && !m_Data.SalonChairData.HasJustUnlocked)
            {
                OnIsUnlocked?.Invoke();
                m_CustomerHandler.SetupForGameplay();
            }

            if (m_Data.SalonChairData.HasJustUnlocked)
            {
                OnHasJustUnlocked?.Invoke();
                m_Data.SalonChairData.HasJustUnlocked = false;
                m_Data.Save();
                if(m_DoSetupCustomerHandlerOnHasJustUnlocked)
                    m_CustomerHandler.SetupForGameplay();
            }

            m_MainServiceCleanSpriteFillController.SetFillAmount(0);
            m_CallWorkerUIController.Setup(this);
            m_IsPlayerOrdersLocked = false;

            m_TotalRevenue = 0;
        }

        private void OnEnable()
        {
            m_TaskTrigger.OnTaskStart += OnTaskStart;
        }

        private void OnDisable()
        {
            m_TaskTrigger.OnTaskStart -= OnTaskStart;
        }

        //----Step 1---
        public void SitOnTheSalonChair()
        {
            if (CanSitOnTheSalonChair())
            {
                m_IsCustomerSitting = true;

                m_IsCustomerVIP = false;
                m_PerOrderTipVIP = 0;
                m_LastTipVIP = 0;

                m_IsPlayerOrdersLocked = false;

                CustomerFirstOrderInfo customerFirstOrderInfo = m_CustomerHandler.CurrentCustomer.GetSalonFirstOrder();
                
                m_OrderIndexNumber = 0;
                m_CallWorkerUIController.SetupWorkerOrder(customerFirstOrderInfo.OrderConsumable);
                m_TaskTrigger.enabled = false;
                m_CallWorkerUIController.SetActiveState(true);
                SetSalonChairCloth(customerFirstOrderInfo.OrderConsumable);

                CustomerWaitState customerWaitState = CustomerWaitState.Happy;
                if (m_CustomerHandler.GetCurrentCustomer() != null)
                {
                    customerWaitState = m_CustomerHandler.GetCurrentCustomer().GetWaitState();
                }

                CustomerCommonSetting commonSettings = m_CustomerHandler.GetCurrentCustomer().GetCommonSetting();
                int tipVaue = commonSettings.GetTip(customerWaitState);
                m_RevenuUIController.ShowTip(tipVaue, customerWaitState);

                if (customerWaitState == CustomerWaitState.Happy)
                {
                    GlobalEventHolder.OnCustomerSitHappy?.Invoke();
                }

                if (m_CustomerHandler.GetCurrentCustomer() != null)
                {
                    m_IsCustomerVIP = m_CustomerHandler.GetCurrentCustomer().IsCustomerVIP();
                }

                if (m_IsCustomerVIP)
                {
                    m_PerOrderTipVIP = commonSettings.GetPerOrderTipVIP();
                    m_LastTipVIP = commonSettings.GetLastOrderTipVIP();
                }

                GlobalEventHolder.OnCoinsCollected?.Invoke(tipVaue, this);
                GlobalEventHolder.OnTipCoinsCollected?.Invoke(tipVaue);

                OnCustomerSits?.Invoke();
            }
        }


        //----Step 2---
        public void ServeFirstOrder()
        {
            CustomerFirstOrderInfo customerFirstOrderInfo = m_CustomerHandler.GetCurrentCustomer().GetSalonFirstOrder();
            DataConsumable dataConsumable = customerFirstOrderInfo.OrderConsumable;
            if (WorkerManager.Serve(this, dataConsumable))
            {
                m_TaskTrigger.enabled = true;
                m_CallWorkerUIController.SetActiveState(false);
                OnCustomerCallsWorker?.Invoke();
            }
            else
            {
                GlobalEventHolder.OnHintByConsumable?.Invoke(dataConsumable);
                SoundManager.PlaySound(SoundType.TaskFailure);
                VibrationManager.Play(HapticType.TaskFailConsumableHint);
            }
        }

        //----Step 3---
        public void WorkerReachedMainServiceSeat(WorkerController workerController, Vector3 workerOrderOrigin, out bool hasExtraOrder)
        {
            workerController.transform.SetParent(m_WorkerPoint);
            workerController.transform.localPosition = Vector3.zero;
            workerController.GetSortingGroup().enabled = false;
            m_CurrentWorkerServing = workerController;
            OnCustomerServeStart?.Invoke();

            GlobalEventHolder.OnWorkerServesOrder?.Invoke();

            m_CurrentWorkerServing = workerController;

            CustomerFirstOrderInfo dataCustomerFirstOrder = m_CustomerHandler.GetCurrentCustomer().GetSalonFirstOrder();

            DataConsumable firstOrder = dataCustomerFirstOrder.OrderConsumable;
            // m_CustomerHandler.GetCurrentCustomer().ShowApron(firstOrder);

            // m_CurrentHoldingOrder = Instantiate(firstOrder.ConsumableTrayPrefab, m_OrderPosition).transform;
            // m_CurrentHoldingOrder.position = workerOrderOrigin;
            // m_CurrentHoldingOrder.DOJump(m_OrderPosition.position, 0.5f, 1, 0.5f);
            // OnCustomerServeStart?.Invoke();

            float workerServingDuration = workerController.ServingDuration;

            hasExtraOrder = false;

            List<CustomerOrderInfo> customerOrderInfo = m_CustomerHandler.GetCurrentCustomer().GetSalonOrders();
            if (customerOrderInfo != null)
            {
                if (customerOrderInfo.Count > 0)
                {
                    hasExtraOrder = true;
                }

                m_TotalCurrentOrders = customerOrderInfo.Count;
                m_WorkerServingDuration = (float)workerServingDuration / (customerOrderInfo.Count + 1);
            }
            else
            {
                m_WorkerServingDuration = workerServingDuration;
                m_TotalCurrentOrders = 0;
            }


            CustomerCommonSetting commonSettings = m_CustomerHandler.GetCurrentCustomer().GetCommonSetting();

            int baseRevenue = commonSettings.GetBaseRevenue() + workerController.OrderCost;
            m_TotalRevenue += baseRevenue;
            GlobalEventHolder.OnServiceCoinsCollected?.Invoke(baseRevenue);

            // m_CustomerHandler.GetCurrentCustomer().SetMainServiceAnimationState();
            if (hasExtraOrder == false)
            {
                m_MainServiceCleanSpriteFillController.StartFill(0, 1, m_WorkerServingDuration);
            }
            else
            {
                m_MainServiceCleanSpriteFillController.StartFill(0, m_BaseWorkerServeFill, m_WorkerServingDuration);
            }

            CoroutineManager.LateAction(ShowNextOrder, m_WorkerServingDuration);
        }

        //----Step 4---
        public void ShowNextOrder()
        {
            CustomerSalonController currentCustomer = m_CustomerHandler.GetCurrentCustomer();
            if (currentCustomer != null)
            {
                List<CustomerOrderInfo> customerOrders = currentCustomer.GetSalonOrders();
                if (customerOrders != null &&
                    m_OrderIndexNumber < customerOrders.Count)
                {
                    CustomerOrderInfo currentOrder = customerOrders[m_OrderIndexNumber];
                    m_CurrentOrdersInfo = new List<CurrentOrderInfo>();
                    m_CurrentOrderItems = new List<DataConsumable>();

                    foreach (var order in currentOrder.OrdersConsumable)
                    {
                        CurrentOrderInfo info = new CurrentOrderInfo();
                        info.Order = order;
                        info.HasBeenServed = false;
                        m_CurrentOrdersInfo.Add(info);
                        m_CurrentOrderItems.Add(order);
                    }

                    m_OrderUIController.CleanPreviousOrders(MainServiceOrderUIController.OrderStatus.None);
                    List<Vector3> uiOrderPositions = m_OrderUIController.SetOrders(currentOrder.OrdersConsumable, currentCustomer.GetSalonFirstOrder(), MainServiceOrderUIController.OrderStatus.New);

                    for (int i = 0; i < m_CurrentOrdersInfo.Count && i < uiOrderPositions.Count; i++)
                    {
                        m_CurrentOrdersInfo[i].UIOrderPosition = uiOrderPositions[i];
                    }


                    CheckChairLeaveOrder();

                    m_WaitDuration = m_WorkerServingDuration;
                    m_OrderIndexNumber++;
                    m_IsCustomerWaitingToBeServed = true;

                    OnCustomerNextOrderShown?.Invoke();
                    OnCustomerNewOrderBunchAsked?.Invoke(currentCustomer, currentCustomer.GetSalonFirstOrder(), m_CurrentOrderItems);

                    SoundManager.PlaySound(SoundType.MainServiceNextOrderDisplay);
                }
                else
                {
                    ServeComplete();
                }
            }
        }

        //----Step 5---
        private void OnTaskStart(TaskTarget taskTarget)
        {
            if (taskTarget.TryGetComponent(out IEnvironmentInteractable interactable))
            {
                if (m_CustomerHandler.GetCurrentCustomer() != null
                    && m_IsCustomerWaitingToBeServed
                    && !m_IsPlayerOrdersLocked)
                {
                    List<DataConsumable> deliveredOrders = new List<DataConsumable>();
                    List<DataConsumable> currentOrders = new List<DataConsumable>();
                    m_CurrentOrderItems = new List<DataConsumable>();
                    bool hasBeenServedSomething = false;
                    foreach (var currentOrder in m_CurrentOrdersInfo)
                    {
                        if (currentOrder.HasBeenServed == false)
                        {
                            var items = interactable.GetDataConsumable(currentOrder.Order);
                            if (items != null && items.Item1)
                            {
                                m_TotalRevenue += items.Item2;
                                currentOrder.HasBeenServed = true;
                                hasBeenServedSomething = true;
                                deliveredOrders.Add(currentOrder.Order);
                                GlobalEventHolder.OnOrderCoinsCollected?.Invoke(items.Item2);
                            }
                            else
                            {
                                currentOrders.Add(currentOrder.Order);
                                m_CurrentOrderItems.Add(currentOrder.Order);
                            }
                        }
                    }

                    if (hasBeenServedSomething)
                    {
                        OnOrderItemsDelivered?.Invoke(deliveredOrders);
                    }


                    if (m_CurrentOrdersInfo.TrueForAll((x) => x.HasBeenServed))
                    {
                        m_OrderUIController.CleanPreviousOrders(MainServiceOrderUIController.OrderStatus.Complete);
                        m_IsCustomerWaitingToBeServed = false;

                        float fillFrom = m_TotalCurrentOrders == 0 ? 0 : (float)(m_OrderIndexNumber - 1) / (float)m_TotalCurrentOrders;
                        float fillTo = m_TotalCurrentOrders == 0 ? 0 : (float)(m_OrderIndexNumber) / (float)m_TotalCurrentOrders;

                        if (m_OrderIndexNumber - 1 == 0)
                        {
                            fillFrom = m_BaseWorkerServeFill;
                        }

                        fillFrom = fillFrom < 0 ? 0 : fillFrom;

                        if (m_IsCustomerVIP)
                        {
                            m_RevenuUIController.ShowReveneu(m_PerOrderTipVIP);
                            GlobalEventHolder.OnCoinsCollected?.Invoke(m_PerOrderTipVIP, this);
                        }

                        m_MainServiceCleanSpriteFillController.StartFill(fillFrom, fillTo, m_WaitDuration);

                        GlobalEventHolder.OnCustomerOrderServed?.Invoke();
                        OnCustomerOrderServed?.Invoke();
                        CoroutineManager.LateAction(ShowNextOrder, m_WaitDuration);

                        m_TaskTrigger.SendTaskResult(TaskResult.Success);
                        TaskTargetTryToMoveToStandingNode(taskTarget, TaskResult.Success);
                    }
                    else if (hasBeenServedSomething == true)
                    {
                        m_OrderUIController.CleanPreviousOrders(MainServiceOrderUIController.OrderStatus.None);
                        List<Vector3> uiOrderPositions = m_OrderUIController.SetOrders(currentOrders, m_CustomerHandler.GetCurrentCustomer().GetSalonFirstOrder(), MainServiceOrderUIController.OrderStatus.Update);

                        int uiOrderCount = 0;
                        for (int i = 0; i < m_CurrentOrdersInfo.Count && uiOrderCount < uiOrderPositions.Count; i++)
                        {
                            if (!m_CurrentOrdersInfo[i].HasBeenServed)
                            {
                                m_CurrentOrdersInfo[i].UIOrderPosition = uiOrderPositions[uiOrderCount];
                                uiOrderCount++;
                            }
                        }

                        CheckChairLeaveOrder();

                        m_TaskTrigger.SendTaskResult(TaskResult.Success);
                        TaskTargetTryToMoveToStandingNode(taskTarget, TaskResult.Success);
                    }
                    else
                    {
                        foreach (var currentOrder in m_CurrentOrdersInfo)
                        {
                            if (currentOrder.HasBeenServed == false)
                            {
                                GlobalEventHolder.OnHintByConsumable?.Invoke(currentOrder.Order);
                            }
                        }
                        GlobalEventHolder.OnHintByKey?.Invoke(Tutorial.HintKey.BedWrongOrder);
                        m_TaskTrigger.SendTaskResult(TaskResult.Failed);
                        TaskTargetTryToMoveToStandingNode(taskTarget, TaskResult.Failed);
                        VibrationManager.Play(HapticType.TaskFailConsumableHint);
                        Debug.Log("ADEEL TASK FAILED 1");
                    }

                }
                else if(m_IsSalonChairDirty)
                {
                    OnMainServiceAreaCleanStart?.Invoke();
                    m_MainServiceDirtySpriteFillController.StartFill(1f, 0f, m_CleaningDuration);
                    interactable.EngageInteractable(m_CleaningDirection);
                    m_CustomerHandler.DirtyBlanketAnimationHandler.PlayCleaning(() =>
                    {
                        m_CustomerHandler.PillowAnimationHandler.PlayCleaning(null);
                    });
                    m_IsSalonChairBeingCleaned = true;
                    CoroutineManager.LateAction(() =>
                    {
                        m_IsSalonChairBeingCleaned = false;
                        m_MainServiceCleanSpriteFillController.DOKill();
                        m_MainServiceCleanSpriteFillController.SetFillAmount(0);
                        m_MainServiceCleanSpriteFillController.SetFillAlphaValue(1f);
                        m_MainServiceDirtySpriteFillController.SetFillAlphaValue(0f);
                        m_MainServiceDirtySpriteFillController.SetFillAmount(1);
                        m_IsSalonChairDirty = false;
                        OnMainServiceAreaCleanComplete?.Invoke();
                        m_TaskTrigger.SendTaskResult(TaskResult.Success);
                        m_CustomerHandler.DefaultBlanketAnimationHandler.PlayCleaned(() =>
                        {
                            m_CustomerHandler.DirtyBlanketAnimationHandler.PlayCleaned(() =>
                            {
                                m_CustomerHandler.DirtyBlanketAnimationHandler.FadeOut(true);
                                m_CustomerHandler.PillowAnimationHandler.PlayCleaned(null);
                            }, false);
                        }, true);
                        VibrationManager.Play(HapticType.MainServiceCleaningComplete);
                        TaskTargetTryToMoveToStandingNode(taskTarget, TaskResult.Success);
                    }, m_CleaningDuration);
                }
                else
                {
                    m_TaskTrigger.SendTaskResult(TaskResult.Failed);
                    GlobalEventHolder.OnHintByKey?.Invoke(Tutorial.HintKey.BedHasNoTask);
                    TaskTargetTryToMoveToStandingNode(taskTarget, TaskResult.Failed);
                    VibrationManager.Play(HapticType.TaskFailNormalHint);
                    Debug.Log("ADEEL TASK FAILED 2");
                }
            }
            else
            {
                m_TaskTrigger.SendTaskResult(TaskResult.Failed);
                TaskTargetTryToMoveToStandingNode(taskTarget, TaskResult.Failed);
                Debug.Log("ADEEL TASK FAILED 3");
            }
        }

        private void TaskTargetTryToMoveToStandingNode(TaskTarget taskTarget, TaskResult taskResult)
        {
            if (m_UseStandingNode
                && m_StandingNode.TryGetComponent(out TaskEmptyTrigger taskEmptyTrigger))
            {
                if(taskResult == TaskResult.Success)
                {
                    StartCoroutine(TaskTargetTryToMoveToStandingNodeAfterDelay(m_DelayBeforeStandingNodeOnSuccess, taskTarget, taskEmptyTrigger));
                }
                else
                {
                    StartCoroutine(TaskTargetTryToMoveToStandingNodeAfterDelay(m_DelayBeforeStandingNodeOnFailure, taskTarget, taskEmptyTrigger));
                }
            }
        }

        IEnumerator TaskTargetTryToMoveToStandingNodeAfterDelay(float delay, TaskTarget taskTarget, TaskEmptyTrigger taskEmptyTrigger)
        {
            float delayCounter = 0;
            while (delayCounter < delay)
            {
                yield return null;

                if (taskTarget.HasTasks() || LevelManager.HasGameEnded())
                {
                    yield break;
                }

                delayCounter += Time.deltaTime;
            }

            if (!taskTarget.HasTasks() && !LevelManager.HasGameEnded())
            {
                taskEmptyTrigger.OnClicked();
            }
        }


        //----Step 6---
        private void ServeComplete()
        {
            // if (m_CurrentHoldingOrder != null)
            // {
            //     m_CurrentHoldingOrder.DOKill();
            //     Destroy(m_CurrentHoldingOrder.gameObject);
            // }

            if (m_IsCustomerVIP)
            {
                m_TotalRevenue += m_LastTipVIP;
            }

            // Additional revenue brings revenue that customer has generated after having treatment somewhere else, like reception counter
            int additionalRevenue = m_CustomerHandler.GetCurrentCustomer().GetAdditionalRevenue();
            m_TotalRevenue += additionalRevenue;
            GlobalEventHolder.OnOrderCoinsCollected?.Invoke(additionalRevenue);

            m_RevenuUIController.ShowReveneu(m_TotalRevenue);

            GlobalEventHolder.OnCoinsCollected?.Invoke(m_TotalRevenue, this);

            GlobalEventHolder.OnCustomerServed?.Invoke(this);

            m_TotalRevenue = 0;
            m_IsCustomerSitting = false;

            m_CurrentWorkerServing.GetSortingGroup().enabled = true;
            m_CurrentWorkerServing.transform.SetParent(null);
            m_CurrentWorkerServing.ServeComplete();
            m_CurrentWorkerServing = null;
            OnCustomerServeComplete?.Invoke();
            m_CustomerHandler.CustomerLeaves();
            m_IsSalonChairDirty = true;
            m_MainServiceCleanSpriteFillController.SetFillAlphaValue(0f, m_FillColorChangeDuration);
            m_MainServiceDirtySpriteFillController.SetFillAlphaValue(1f, m_FillColorChangeDuration);
        }
        

        //----Step 7---
        private void SetSalonChairCloth(DataConsumable OrderType)
        {
            /*SalonChairClothInfo salonChairClothInfo = m_SalonChairClothsInfo.Find((x) => x.OrderType == OrderType);
            if (salonChairClothInfo != null)
            {
                m_SalonChairCloth.sprite = salonChairClothInfo.SalonChairClothSprite;
                m_OrderSymbol.sprite = salonChairClothInfo.OrderSymbolSprite;
            }*/
        }


        private void CheckChairLeaveOrder()
        {
            if (m_CurrentOrdersInfo != null)
            {
                DataConsumable currentLeaveOrder = null;
                foreach (var currentOrderInfo in m_CurrentOrdersInfo)
                {
                    if (currentOrderInfo.HasBeenServed == false &&
                        m_ChairLeaveOrders.Contains(currentOrderInfo.Order))
                    {
                        currentLeaveOrder = currentOrderInfo.Order;
                    }
                }

                if (currentLeaveOrder != null)
                {
                    if (m_CustomerHandler.GetCurrentCustomer() != null)
                    {
                        OnCustomerLeaveForOrder?.Invoke();
                        m_CustomerHandler.GetCurrentCustomer().SetCustomerForChairLeaveOrder(currentLeaveOrder);
                        return;
                    }
                }
            }
        }

        public void ResitAfterLeaveOrder()
        {
            float fillFrom = m_TotalCurrentOrders == 0 ? 0 : (float)(m_OrderIndexNumber - 1) / (float)m_TotalCurrentOrders;
            float fillTo = m_TotalCurrentOrders == 0 ? 0 : (float)(m_OrderIndexNumber) / (float)m_TotalCurrentOrders;

            if (m_OrderIndexNumber - 1 == 0)
            {
                fillFrom = m_BaseWorkerServeFill;
            }

            fillFrom = fillFrom < 0 ? 0 : fillFrom;
            m_MainServiceCleanSpriteFillController.StartFill(fillFrom, fillTo, 0.1f);

            OnCustomerComesBackAfterLeaveOrder?.Invoke();
        }

        public bool CanSitOnTheSalonChair()
        {
            return m_IsSalonChairDirty == false && m_IsCustomerSitting == false;
        }

        #region Helper
        public void LockPlayerOrders()
        {
            m_IsPlayerOrdersLocked = true;
        }

        public void UnlockPlayerOrders()
        {
            m_IsPlayerOrdersLocked = false;
        }

        public void CleanPreviousOrders()
        {
            m_OrderUIController.CleanPreviousOrders(MainServiceOrderUIController.OrderStatus.Complete);
        }

        public void AddToRevenue(int revenue)
        {
            m_TotalRevenue += revenue;
            GlobalEventHolder.OnOrderCoinsCollected?.Invoke(revenue);
        }

        public MainServiceCallWorkerUIController GetCallWorkerUIController()
        {
            return m_CallWorkerUIController;
        }

        public bool IsMainServiceSeatDirty()
        {
            return m_IsSalonChairDirty;
        }

        public bool HasWorkerServing()
        {
            if (m_CurrentWorkerServing != null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        //Send orders with costs
        public void FillCurrentPlayerOrders(List<Tuple<DataConsumable, int>> nonWorkerOrders)
        {
            if (m_CurrentOrdersInfo != null && nonWorkerOrders != null)
            {
                List<DataConsumable> currentOrders = new List<DataConsumable>();
                bool hasBeenServedSomething = false;
                foreach (var currentOrder in m_CurrentOrdersInfo)
                {
                    if (currentOrder.HasBeenServed == false)
                    {
                        var item = nonWorkerOrders.Find((x) => x.Item1 == currentOrder.Order);
                        if (item != null)
                        {
                            m_TotalRevenue += item.Item2;
                            currentOrder.HasBeenServed = true;
                            GlobalEventHolder.OnOrderCoinsCollected?.Invoke(item.Item2);
                        }
                        else
                        {
                            currentOrders.Add(currentOrder.Order);
                        }
                    }
                }

                if (m_CurrentOrdersInfo.TrueForAll((x) => x.HasBeenServed))
                {
                    m_OrderUIController.CleanPreviousOrders(MainServiceOrderUIController.OrderStatus.Complete);
                    m_IsCustomerWaitingToBeServed = false;

                    float fillFrom = m_TotalCurrentOrders == 0 ? 0 : (float)(m_OrderIndexNumber - 1) / (float)m_TotalCurrentOrders;
                    float fillTo = m_TotalCurrentOrders == 0 ? 0 : (float)(m_OrderIndexNumber) / (float)m_TotalCurrentOrders;

                    if (m_OrderIndexNumber - 1 == 0)
                    {
                        fillFrom = m_BaseWorkerServeFill;
                    }

                    fillFrom = fillFrom < 0 ? 0 : fillFrom;

                    if (m_IsCustomerVIP)
                    {
                        m_RevenuUIController.ShowReveneu(m_PerOrderTipVIP);
                        GlobalEventHolder.OnCoinsCollected?.Invoke(m_PerOrderTipVIP, this);
                    }

                    m_MainServiceCleanSpriteFillController.StartFill(fillFrom, fillTo, m_WaitDuration);
                    CoroutineManager.LateAction(ShowNextOrder, m_WaitDuration);
                }
                else if (hasBeenServedSomething == true)
                {
                    m_OrderUIController.CleanPreviousOrders(MainServiceOrderUIController.OrderStatus.None);
                    List<Vector3> uiOrderPositions = m_OrderUIController.SetOrders(currentOrders, m_CustomerHandler.GetCurrentCustomer().GetSalonFirstOrder(), MainServiceOrderUIController.OrderStatus.Update);

                    int uiOrderCount = 0;
                    for (int i = 0; i < m_CurrentOrdersInfo.Count && uiOrderCount < uiOrderPositions.Count; i++)
                    {
                        if (!m_CurrentOrdersInfo[i].HasBeenServed)
                        {
                            m_CurrentOrdersInfo[i].UIOrderPosition = uiOrderPositions[uiOrderCount];
                            uiOrderCount++;
                        }
                    }
                }
            }
        }

        // Returns the Order Type and UI Order Position
        public List<Tuple<DataConsumable, Vector3>> GetCurrentPlayerOrders()
        {
            if (m_CurrentOrdersInfo != null)
            {
                List<Tuple<DataConsumable, Vector3>> ordersInfo = new List<Tuple<DataConsumable, Vector3>>();

                foreach (var orderInfo in m_CurrentOrdersInfo)
                {
                    if (!orderInfo.HasBeenServed)
                    {
                        Tuple<DataConsumable, Vector3> temOrderInfo = new Tuple<DataConsumable, Vector3>(
                            orderInfo.Order,
                            orderInfo.UIOrderPosition
                            );
                        ordersInfo.Add(temOrderInfo);
                    }
                }

                return ordersInfo;
            }

            return null;
        }

        #endregion
    }

}
