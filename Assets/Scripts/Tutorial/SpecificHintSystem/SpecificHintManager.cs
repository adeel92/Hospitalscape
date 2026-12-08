using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;
using NaughtyAttributes;
using Isometric.Player;
using Isometric.Environment;
using Isometric.Customer;
using Isometric.Data;

namespace Isometric.Tutorial
{
    public class SpecificHintManager : MonoBehaviour
    {
        public static SpecificHintManager s_Instance;

        [Header("---Setup---")]
        [SerializeField] float m_BaseHintDelay;
        [SerializeField] List<SpecificHintCallInfo> m_CallInfo;

        [Header("---Counter Table Drag---")]
        [SerializeField] float m_CounterTableDragGestureDuration;
        [SerializeField] Transform m_CounterTableDragGesture;
        [SerializeField] TrailRenderer m_CounterTableDragGestureTrail;
        [SerializeField] Transform m_CounterTableDragGestureStartPosition;
        [SerializeField] Vector3 m_CounterTableDragGestureEndPositionOffset;
        Sequence m_DragCounterTableSequence = null;

        [Header("---Salon Chair Drag---")]
        [SerializeField] float m_MainServiceDragGestureDuration;
        [SerializeField] Transform m_MainServiceDragGesture;
        [SerializeField] TrailRenderer m_MainServiceDragGestureTrail;
        [SerializeField] Transform m_MainServiceDragGestureStartPosition;
        [SerializeField] Vector3 m_MainServiceDragGestureEndPositionOffset;
        Sequence m_DragMainServiceSequence = null;

        [Header("---Station Drag---")]
        [SerializeField] float m_StationDragGestureDuration;
        [SerializeField] Transform m_StationDragGesture;
        [SerializeField] TrailRenderer m_StationDragGestureTrail;
        [SerializeField] Vector3 m_StationDragGestureStartPositionOffset;
        Sequence m_DragStationSequence = null;


        [Header("---Tap---")]
        [SerializeField] GameObject m_GestureTap;
        [SerializeField] Vector3 m_MainServiceGestureTapOffset;
        [SerializeField] Vector3 m_CounterTableGestureTapOffset;
        // [SerializeField] Vector3 m_CafeChairGestureTapOffset;


        [Header("---Values---")]
        [SerializeField, ReadOnly] bool m_IsObserving = false;
        [SerializeField, ReadOnly] bool m_IsIdle = false;
        [SerializeField, ReadOnly] bool m_CanCustomerSitOnTheMainService;

        [SerializeField, ReadOnly] List<SpecificHintTarget> m_SpecificHintTargets;
        [SerializeField, ReadOnly] PlayerController m_PlayerController;
        [SerializeField, ReadOnly] CounterTableController m_CounterTableController;
        [SerializeField, ReadOnly] List<MainServiceController> m_MainServiceControllers;
        // [SerializeField, ReadOnly] List<CafeChairController> m_CafeChairControllers;
        [SerializeField, ReadOnly] List<Tuple<DataConsumable, Vector3>> m_CurrentSalonCustomerOrders;
        // [SerializeField, ReadOnly] List<Tuple<DataConsumable, Vector3>> m_CurrentCafeCustomerOrders;

        Coroutine m_IdleCheker = null;
        Coroutine m_PlayerTaskChecker = null;
        Coroutine m_CheckSalonCustomers = null;


        private void Awake()
        {
            if (s_Instance == null)
            {
                s_Instance = this;
                m_SpecificHintTargets = new List<SpecificHintTarget>();
                m_MainServiceControllers = new List<MainServiceController>();
                // m_CafeChairControllers = new List<CafeChairController>();
                m_CurrentSalonCustomerOrders = new List<Tuple<DataConsumable, Vector3>>();
                // m_CurrentCafeCustomerOrders = new List<Tuple<DataConsumable, Vector3>>();
            }
        }

        private void OnEnable()
        {
            GlobalEventHolder.OnGameLost += OnGameEnded;
            GlobalEventHolder.OnGameWon += OnGameEnded;
        }

        private void OnDisable()
        {
            GlobalEventHolder.OnGameLost -= OnGameEnded;
            GlobalEventHolder.OnGameWon -= OnGameEnded;
        }

        public static void Setup()
        {
            if (s_Instance == null)
            {
                PrintNullInstanceError();
                return;
            }

            int index = DataManager.CurrentMapLevelIndex;

            foreach (var callInfo in s_Instance.m_CallInfo)
            {
                if (callInfo.LevelIndexFrom <= index && index <= callInfo.LevelIndexTo)
                {
                    s_Instance.m_BaseHintDelay = callInfo.BaseHintDelay;
                    break;
                }
            }

            s_Instance.m_IsObserving = true;
            ResetCheckers();
        }

        public static void StopSpecificHintManager()
        {
            if (s_Instance == null)
            {
                PrintNullInstanceError();
                return;
            }

            s_Instance.m_IsObserving = false;
            s_Instance.m_IsIdle = false;

            s_Instance.StopIdleChecker();
            s_Instance.StopPlayerTaskChecker();
            s_Instance.StopSalonCustomersPickedChecker();

            //Gestures
            s_Instance.StopCounterTableDragGesture();
            s_Instance.StopMainServiceDragGesture();
            s_Instance.StopGestureTap();
            s_Instance.StopStationDragGesture();

            s_Instance.m_CurrentSalonCustomerOrders.Clear();
            // s_Instance.m_CurrentCafeCustomerOrders.Clear();
        }

        public static void ResetCheckers()
        {
            if (s_Instance == null)
            {
                PrintNullInstanceError();
                return;
            }

            s_Instance.m_IsIdle = false;

            s_Instance.StopIdleChecker();
            s_Instance.StopPlayerTaskChecker();
            s_Instance.StopSalonCustomersPickedChecker();

            //Gestures
            s_Instance.StopCounterTableDragGesture();
            s_Instance.StopMainServiceDragGesture();
            s_Instance.StopGestureTap();
            s_Instance.StopStationDragGesture();

            s_Instance.m_CurrentSalonCustomerOrders.Clear();
            // s_Instance.m_CurrentCafeCustomerOrders.Clear();

            s_Instance.m_IdleCheker = s_Instance.StartCoroutine(s_Instance.IdleChecker());
        }


        #region Idle Observer
        private void StopIdleChecker()
        {
            if (m_IdleCheker != null)
            {
                StopCoroutine(m_IdleCheker);
            }
        }

        IEnumerator IdleChecker()
        {
            while (true)
            {
                yield return new WaitWhile(() => m_PlayerController != null && m_PlayerController.HasTasks() || TutorialManager.IsInTutorial());

                float delayCounter = 0;
                while (true)
                {
                    delayCounter += Time.deltaTime;

                    if (m_PlayerController.HasTasks() || TutorialManager.IsInTutorial())
                    {
                        break;
                    }

                    if (delayCounter > m_BaseHintDelay)
                    {
                        CheckHintSteps();
                        m_IsIdle = true;
                        yield break;
                    }

                    yield return null;
                }

                yield return null;
            }
        }
        #endregion

        #region Hint Steps
        private void CheckHintSteps()
        {
            StopPlayerTaskChecker();
            m_PlayerTaskChecker = StartCoroutine(PlayerTaskChecker());
            StopSalonCustomersPickedChecker();
            m_CheckSalonCustomers = StartCoroutine(CheckSalonCustomersPicked());

            if (CheckIfAnyCustomerHasUndecidedFirstOrder()) {}
            else if (CheckIfAnyCounterCustomerCanSitOnMainService()) {}
            else if (CheckIfAnyCustomerCanSitOnMainService()) {}
            else if (CheckIfAllCustomersHaveCalledWorker()) {}
            // else if(CheckPlayerTrayAndServeCounterTableCustomer()) {}
            else if(CheckPlayerTrayAndServeCustomer()) {}
            else if(CheckStationWithSalonOrders()) { }
            // else if(CheckStationWithCafeOrders()) { }
            else if(CheckIfAllSalonAndCafeChairsAreClean()) {}
            else { ResetCheckers(); }
        }

        private void StopGestureTap()
        {
            m_GestureTap.SetActive(false);
        }
        #endregion

        #region Player Task Checker
        private void StopPlayerTaskChecker()
        {
            if (m_PlayerTaskChecker != null)
            {
                StopCoroutine(m_PlayerTaskChecker);
                m_PlayerTaskChecker = null;
            }
        }

        IEnumerator PlayerTaskChecker()
        {
            while (true)
            {
                if (m_PlayerController.HasTasks())
                {
                    ResetCheckers();
                }

                yield return null;
            }
        }

        private void StopSalonCustomersPickedChecker()
        {
            if (m_CheckSalonCustomers != null)
            {
                StopCoroutine(m_CheckSalonCustomers);
                m_CheckSalonCustomers = null;
            }
        }

        IEnumerator CheckSalonCustomersPicked()
        {
            while (true)
            {
                List<CustomerSalonController> salonCustomers = CustomerManager.GetAllSalonCustomer();
                CustomerSalonController salonCustomerPicked = salonCustomers.Find((x) => x.IsPicked());

                if(salonCustomerPicked != null)
                {
                    ResetCheckers();
                }

                yield return null;
            }
        }
        #endregion

        #region Salon Chair Empty Check
        private void StopMainServiceDragGesture()
        {
            m_DragMainServiceSequence.Kill();
            m_DragMainServiceSequence = null;
            m_MainServiceDragGesture.gameObject.SetActive(false);
        }

        private void StopCounterTableDragGesture()
        {
            m_DragCounterTableSequence.Kill();
            m_DragCounterTableSequence = null;
            m_CounterTableDragGesture.gameObject.SetActive(false);
        }

        private bool CheckIfAnyCustomerHasUndecidedFirstOrder()
        {
            bool hasCustomerInQueue = CustomerManager.HasACustomerInQueueForUndecidedOrder();
            if (hasCustomerInQueue && m_CounterTableController != null && !m_CounterTableController.HasCustomer())
            {
                StopCounterTableDragGesture();
                Vector3 startPosition = m_CounterTableDragGestureStartPosition.position;
                Vector3 endPosition = m_CounterTableController.transform.position + m_CounterTableDragGestureEndPositionOffset;

                m_CounterTableDragGesture.position = startPosition;

                m_CounterTableDragGestureTrail.gameObject.SetActive(true);

                m_DragCounterTableSequence = DOTween.Sequence();

                m_DragCounterTableSequence.Append(
                    m_CounterTableDragGesture.DOMove(endPosition, m_CounterTableDragGestureDuration).OnComplete(() => 
                    {
                        m_CounterTableDragGestureTrail.gameObject.SetActive(false);
                    })
                );

                m_DragCounterTableSequence.Append(
                    m_CounterTableDragGesture.DOMove(startPosition, m_CounterTableDragGestureDuration * 0.3f).OnComplete(() =>
                    {
                        m_CounterTableDragGestureTrail.Clear();
                        m_CounterTableDragGestureTrail.gameObject.SetActive(true);
                    })
                );

                m_DragCounterTableSequence.SetLoops(-1, LoopType.Restart);

                m_CounterTableDragGesture.gameObject.SetActive(true);

                return true;
            }
            else
            {
                return false;
            }
        }

        private bool CheckIfAnyCounterCustomerCanSitOnMainService()
        {
            if(m_CounterTableController == null)
            {
                return false;
            }
            
            bool hasCustomer = m_CounterTableController.HasCustomer();
            bool hasCustomerFirstOrderDecided = m_CounterTableController.HasCustomerFirstOrderDetectionComplete();
            MainServiceController targetMainService = m_MainServiceControllers.Find((x) => x.CanSitOnTheSalonChair());
            if (hasCustomer && hasCustomerFirstOrderDecided && targetMainService != null)
            {
                StopCounterTableDragGesture();
                Vector3 startPosition = m_CounterTableController.transform.position + m_CounterTableDragGestureEndPositionOffset;
                Vector3 endPosition = targetMainService.transform.position + m_MainServiceDragGestureEndPositionOffset;

                m_CounterTableDragGesture.position = startPosition;

                m_CounterTableDragGestureTrail.gameObject.SetActive(true);

                m_DragCounterTableSequence = DOTween.Sequence();

                m_DragCounterTableSequence.Append(
                    m_CounterTableDragGesture.DOMove(endPosition, m_CounterTableDragGestureDuration).OnComplete(() => 
                    {
                        m_CounterTableDragGestureTrail.gameObject.SetActive(false);
                    })
                );

                m_DragCounterTableSequence.Append(
                    m_CounterTableDragGesture.DOMove(startPosition, m_CounterTableDragGestureDuration * 0.3f).OnComplete(() =>
                    {
                        m_CounterTableDragGestureTrail.Clear();
                        m_CounterTableDragGestureTrail.gameObject.SetActive(true);
                    })
                );

                m_DragCounterTableSequence.SetLoops(-1, LoopType.Restart);

                m_CounterTableDragGesture.gameObject.SetActive(true);

                return true;
            }
            else
            {
                return false;
            }
        }

        private bool CheckIfAnyCustomerCanSitOnMainService()
        {
            bool hasCustomerInQueue = CustomerManager.HasACustomerInQueueForMainService();
            MainServiceController targetMainService = m_MainServiceControllers.Find((x) => x.CanSitOnTheSalonChair());
            if (hasCustomerInQueue && targetMainService != null)
            {
                StopMainServiceDragGesture();
                Vector3 startPosition = m_MainServiceDragGestureStartPosition.position;
                Vector3 endPosition = targetMainService.transform.position + m_MainServiceDragGestureEndPositionOffset;

                m_MainServiceDragGesture.position = startPosition;

                m_MainServiceDragGestureTrail.gameObject.SetActive(true);

                m_DragMainServiceSequence = DOTween.Sequence();

                m_DragMainServiceSequence.Append(
                    m_MainServiceDragGesture.DOMove(endPosition, m_MainServiceDragGestureDuration).OnComplete(() => 
                    {
                        m_MainServiceDragGestureTrail.gameObject.SetActive(false);
                    })
                );

                m_DragMainServiceSequence.Append(
                    m_MainServiceDragGesture.DOMove(startPosition, m_MainServiceDragGestureDuration * 0.3f).OnComplete(() =>
                    {
                        m_MainServiceDragGestureTrail.Clear();
                        m_MainServiceDragGestureTrail.gameObject.SetActive(true);
                    })
                );

                m_DragMainServiceSequence.SetLoops(-1, LoopType.Restart);

                m_MainServiceDragGesture.gameObject.SetActive(true);

                return true;
            }
            else
            {
                return false;
            }
        }
        #endregion

        #region Worker Call Check

        private bool CheckIfAllCustomersHaveCalledWorker()
        {
            MainServiceController targetMainService = m_MainServiceControllers.Find((x) => x.GetCallWorkerUIController().IsWorkerCallButtonActive());

            if (targetMainService != null)
            {
                StopGestureTap();

                Vector3 m_MainServiceCallWorkerTapPosition = targetMainService.transform.position + m_MainServiceGestureTapOffset;
                m_GestureTap.transform.position = m_MainServiceCallWorkerTapPosition;
                m_GestureTap.SetActive(true);

                return true;
            }
            else
            {
                return false;
            }
        }
        #endregion

        #region Clean Salon Chair
        private bool CheckIfAllSalonAndCafeChairsAreClean()
        {
            MainServiceController targetMainService = m_MainServiceControllers.Find((x) => x.IsMainServiceSeatDirty());
            // CafeChairController targetCafeChair = m_CafeChairControllers.Find((x) => x.IsCafeChairDirty());

            if (targetMainService != null)
            {
                StopGestureTap();

                Vector3 m_SalonCallWorkerTapPosition = targetMainService.transform.position + m_MainServiceGestureTapOffset;
                m_GestureTap.transform.position = m_SalonCallWorkerTapPosition;
                m_GestureTap.SetActive(true);

                return true;
            }
            /* if (targetCafeChair != null)
            {
                StopGestureTap();

                Vector3 m_CafeCallWorkerTapPosition = targetCafeChair.transform.position + m_CafeChairGestureTapOffset;
                m_GestureTap.transform.position = m_CafeCallWorkerTapPosition;
                m_GestureTap.SetActive(true);

                return true;
            } */
            else
            {
                return false;
            }
        }

        #endregion

        #region Check Player Tray and Serve
        /* private bool CheckPlayerTrayAndServeCounterTableCustomer()
        {
            if(m_CounterTableController != null)
            {
                if (m_CounterTableController.IsCustomerWaitingToBeServed())
                {
                    List<Tuple<DataConsumable, Vector3>> orders = m_CounterTableController.GetCurrentPlayerOrders();
                    if (orders != null)
                    {
                        List<bool> hasOrders = new List<bool>();
                        foreach (Tuple<DataConsumable, Vector3> order in orders)
                        {
                            if (m_PlayerController.HasItemOnTray(order.Item1))
                            {
                                hasOrders.Add(true);
                            }
                        }

                        if (m_PlayerController.HasTrayCapacity() && hasOrders.Count < orders.Count)
                        {
                            m_CurrentSalonCustomerOrders = GetSortedOutOrders(orders);
                            return false;
                        }

                        if (hasOrders.Count > 0)
                        {
                            StopGestureTap();

                            Vector3 counterTableTapPosition = m_CounterTableController.transform.position + m_CounterTableGestureTapOffset;
                            m_GestureTap.transform.position = counterTableTapPosition;
                            m_GestureTap.SetActive(true);

                            return true;
                        }
                        else if (m_PlayerController.HasTrayCapacity())
                        {
                            m_CurrentSalonCustomerOrders = GetSortedOutOrders(orders);
                            return false;
                        }
                    }
                }
            }

            return false;
        } */

        private bool CheckPlayerTrayAndServeCustomer()
        {
            if(m_CounterTableController != null)
            {
                if (m_CounterTableController.IsCustomerWaitingToBeServed())
                {
                    List<Tuple<DataConsumable, Vector3>> orders = m_CounterTableController.GetCurrentPlayerOrders();
                    if (orders != null)
                    {
                        List<bool> hasOrders = new List<bool>();
                        foreach (Tuple<DataConsumable, Vector3> order in orders)
                        {
                            if (m_PlayerController.HasItemOnTray(order.Item1))
                            {
                                hasOrders.Add(true);
                            }
                        }

                        if (m_PlayerController.HasTrayCapacity() && hasOrders.Count < orders.Count)
                        {
                            m_CurrentSalonCustomerOrders = GetSortedOutOrders(orders);
                            return false;
                        }

                        if (hasOrders.Count > 0)
                        {
                            StopGestureTap();

                            Vector3 counterTableTapPosition = m_CounterTableController.transform.position + m_CounterTableGestureTapOffset;
                            m_GestureTap.transform.position = counterTableTapPosition;
                            m_GestureTap.SetActive(true);

                            return true;
                        }
                        else if (m_PlayerController.HasTrayCapacity())
                        {
                            m_CurrentSalonCustomerOrders = GetSortedOutOrders(orders);
                            return false;
                        }
                    }
                }
            }

            foreach (var mainService in m_MainServiceControllers)
            {
                if (mainService.HasWorkerServing())
                {
                    List<Tuple<DataConsumable, Vector3>> orders = mainService.GetCurrentPlayerOrders();
                    if (orders != null)
                    {
                        List<bool> hasOrders = new List<bool>();
                        foreach (Tuple<DataConsumable, Vector3> order in orders)
                        {
                            if (m_PlayerController.HasItemOnTray(order.Item1))
                            {
                                hasOrders.Add(true);
                            }
                        }

                        if (m_PlayerController.HasTrayCapacity() && hasOrders.Count < orders.Count)
                        {
                            m_CurrentSalonCustomerOrders = GetSortedOutOrders(orders);
                            return false;
                        }

                        if (hasOrders.Count > 0)
                        {
                            StopGestureTap();

                            Vector3 mainServiceCallWorkerTapPosition = mainService.transform.position + m_MainServiceGestureTapOffset;
                            m_GestureTap.transform.position = mainServiceCallWorkerTapPosition;
                            m_GestureTap.SetActive(true);

                            return true;
                        }
                        else if (m_PlayerController.HasTrayCapacity())
                        {
                            m_CurrentSalonCustomerOrders = GetSortedOutOrders(orders);
                            return false;
                        }
                    }
                }
            }

            /* foreach (var cafeChair in m_CafeChairControllers)
            {
                if (cafeChair.HasCustomer())
                {
                    List<Tuple<DataConsumable, Vector3>> orders = cafeChair.GetCurrentPlayerOrders();
                    if (orders != null)
                    {
                        List<bool> hasOrders = new List<bool>();
                        foreach (Tuple<DataConsumable, Vector3> order in orders)
                        {
                            if (m_PlayerController.HasItemOnTray(order.Item1))
                            {
                                hasOrders.Add(true);
                            }
                        }

                        if (m_PlayerController.HasTrayCapacity() && hasOrders.Count < orders.Count)
                        {
                            m_CurrentCafeCustomerOrders = GetSortedOutOrders(orders);
                            return false;
                        }

                        if (hasOrders.Count > 0)
                        {
                            StopGestureTap();

                            Vector3 cafeChairCallWorkerTapPosition = cafeChair.transform.position + m_CafeChairGestureTapOffset;
                            m_GestureTap.transform.position = cafeChairCallWorkerTapPosition;
                            m_GestureTap.SetActive(true);

                            return true;
                        }
                        else if (m_PlayerController.HasTrayCapacity())
                        {
                            m_CurrentCafeCustomerOrders = GetSortedOutOrders(orders);
                            return false;
                        }
                    }
                }
            } */

            return false;
        }

        public List<Tuple<DataConsumable, Vector3>> GetSortedOutOrders(List<Tuple<DataConsumable, Vector3>> orders)
        {
            List<Tuple<DataConsumable, Vector3>> sortedOutOrders = new List<Tuple<DataConsumable, Vector3>>();

            foreach (var order in orders)
            {
                if (!m_PlayerController.HasItemOnTray(order.Item1))
                {
                    Tuple<DataConsumable, Vector3> neededOrder = new Tuple<DataConsumable, Vector3>(order.Item1, order.Item2);
                    sortedOutOrders.Add(neededOrder);
                }
            }

            return sortedOutOrders;
        }
        #endregion


        #region Check Staions
        private bool CheckStationWithSalonOrders()
        {
            if (m_CurrentSalonCustomerOrders != null)
            {
                foreach (var hintTarget in m_SpecificHintTargets)
                {
                    if (hintTarget.GetHintTargetType() == SpecficHintTargetType.Station)
                    {
                        if (hintTarget.HasOrderOutType()
                            && hintTarget.IsOrderOutTypeAvailable()
                            && m_CurrentSalonCustomerOrders.Find((x) => x.Item1 == hintTarget.GetOrderOutType()) != null)
                        {
                            StopGestureTap();

                            Vector3 hintTargetTapPosition = hintTarget.transform.position;
                            if (hintTarget.HasTapOffset())
                            {
                                hintTargetTapPosition += hintTarget.GetTapOffset();
                            }

                            m_GestureTap.transform.position = hintTargetTapPosition;
                            m_GestureTap.SetActive(true);

                            return true;
                        }
                        else if (hintTarget.HasOrderOutType()
                            && !hintTarget.IsOrderOutTypeAvailable()
                            && m_CurrentSalonCustomerOrders.Find((x) => x.Item1 == hintTarget.GetOrderOutType()) != null)
                        {
                            if (hintTarget.HasOrderInType() && !hintTarget.IsOrderInTypeAvailable())
                            {
                                DataConsumable target = hintTarget.GetOrderInType();
                                //Already has on the tray
                                if (m_PlayerController.HasItemOnTray(target))
                                {
                                    StopGestureTap();

                                    Vector3 hintTargetTapPosition = hintTarget.transform.position;
                                    if (hintTarget.HasTapOffset())
                                    {
                                        hintTargetTapPosition += hintTarget.GetTapOffset();
                                    }

                                    m_GestureTap.transform.position = hintTargetTapPosition;
                                    m_GestureTap.SetActive(true);

                                    return true;
                                }
                                else if (m_PlayerController.HasTrayCapacity())
                                {
                                    foreach (var foodInHintTarget in m_SpecificHintTargets) // find the relevant station 
                                    {
                                        if (foodInHintTarget.GetHintTargetType() == SpecficHintTargetType.Station)
                                        {
                                            if (foodInHintTarget.HasOrderOutType()
                                                && foodInHintTarget.IsOrderOutTypeAvailable()
                                                && foodInHintTarget.GetOrderOutType() == target)
                                            {
                                                StopGestureTap();

                                                Vector3 hintTargetTapPosition = foodInHintTarget.transform.position;
                                                if (foodInHintTarget.HasTapOffset())
                                                {
                                                    hintTargetTapPosition += foodInHintTarget.GetTapOffset();
                                                }

                                                m_GestureTap.transform.position = hintTargetTapPosition;
                                                m_GestureTap.SetActive(true);

                                                return true;
                                            }

                                        }
                                    }
                                }
                            }
                        }
                    }
                    else if (hintTarget.GetHintTargetType() == SpecficHintTargetType.StationDragged)
                    { 
                        var orderInfo = m_CurrentSalonCustomerOrders.Find((x) => x.Item1 == hintTarget.GetOrderOutType());

                        if (hintTarget.HasOrderOutType()
                            && hintTarget.IsOrderOutTypeAvailable()
                            && orderInfo != null)
                        {
                            StopStationDragGesture();

                            Vector3 startPosition = orderInfo.Item2 + m_StationDragGestureStartPositionOffset;

                            Vector3 endPosition = hintTarget.transform.position;
                            if (hintTarget.HasDragEndPointOffset())
                            {
                                endPosition += hintTarget.GetDragEndPointOffset();
                            }


                            m_StationDragGesture.position = startPosition;

                            m_StationDragGestureTrail.gameObject.SetActive(true);

                            m_DragStationSequence = DOTween.Sequence();

                            m_DragStationSequence.Append(
                                m_StationDragGesture.DOMove(endPosition, m_StationDragGestureDuration).OnComplete(() =>
                                {
                                    m_StationDragGestureTrail.gameObject.SetActive(false);
                                })
                            );

                            m_DragStationSequence.Append(
                                m_StationDragGesture.DOMove(startPosition, m_StationDragGestureDuration * 0.3f).OnComplete(() =>
                                {
                                    m_StationDragGestureTrail.Clear();
                                    m_StationDragGestureTrail.gameObject.SetActive(true);
                                })
                            );

                            m_DragStationSequence.SetLoops(-1, LoopType.Restart);

                            m_StationDragGesture.gameObject.SetActive(true);

                            return true;
                        }
                    }
                }
            }

            return false;
        }

        /* private bool CheckStationWithCafeOrders()
        {
            if (m_CurrentCafeCustomerOrders != null)
            {
                foreach (var hintTarget in m_SpecificHintTargets)
                {
                    if (hintTarget.GetHintTargetType() == SpecficHintTargetType.Station)
                    {
                        if (hintTarget.HasOrderOutType()
                            && hintTarget.IsOrderOutTypeAvailable()
                            && m_CurrentCafeCustomerOrders.Find((x) => x.Item1 == hintTarget.GetOrderOutType()) != null)
                        {
                            StopGestureTap();

                            Vector3 hintTargetTapPosition = hintTarget.transform.position;
                            if (hintTarget.HasTapOffset())
                            {
                                hintTargetTapPosition += hintTarget.GetTapOffset();
                            }

                            m_GestureTap.transform.position = hintTargetTapPosition;
                            m_GestureTap.SetActive(true);

                            return true;
                        }
                        else if (hintTarget.HasOrderOutType()
                            && !hintTarget.IsOrderOutTypeAvailable()
                            && m_CurrentCafeCustomerOrders.Find((x) => x.Item1 == hintTarget.GetOrderOutType()) != null)
                        {
                            if (hintTarget.HasOrderInType() && !hintTarget.IsOrderInTypeAvailable())
                            {
                                DataConsumable target = hintTarget.GetOrderInType();
                                //Already has on the tray
                                if (m_PlayerController.HasItemOnTray(target))
                                {
                                    StopGestureTap();

                                    Vector3 hintTargetTapPosition = hintTarget.transform.position;
                                    if (hintTarget.HasTapOffset())
                                    {
                                        hintTargetTapPosition += hintTarget.GetTapOffset();
                                    }

                                    m_GestureTap.transform.position = hintTargetTapPosition;
                                    m_GestureTap.SetActive(true);

                                    return true;
                                }
                                else if (m_PlayerController.HasTrayCapacity())
                                {
                                    foreach (var foodInHintTarget in m_SpecificHintTargets) // find the relevant station 
                                    {
                                        if (foodInHintTarget.GetHintTargetType() == SpecficHintTargetType.Station)
                                        {
                                            if (foodInHintTarget.HasOrderOutType()
                                                && foodInHintTarget.IsOrderOutTypeAvailable()
                                                && foodInHintTarget.GetOrderOutType() == target)
                                            {
                                                StopGestureTap();

                                                Vector3 hintTargetTapPosition = foodInHintTarget.transform.position;
                                                if (foodInHintTarget.HasTapOffset())
                                                {
                                                    hintTargetTapPosition += foodInHintTarget.GetTapOffset();
                                                }

                                                m_GestureTap.transform.position = hintTargetTapPosition;
                                                m_GestureTap.SetActive(true);

                                                return true;
                                            }

                                        }
                                    }
                                }
                            }
                        }
                    }
                    else if (hintTarget.GetHintTargetType() == SpecficHintTargetType.StationDragged)
                    {
                        var orderInfo = m_CurrentCafeCustomerOrders.Find((x) => x.Item1 == hintTarget.GetOrderOutType());

                        if (hintTarget.HasOrderOutType()
                            && hintTarget.IsOrderOutTypeAvailable()
                            && orderInfo != null)
                        {
                            StopStationDragGesture();

                            Vector3 startPosition = orderInfo.Item2 + m_StationDragGestureStartPositionOffset;

                            Vector3 endPosition = hintTarget.transform.position;
                            if (hintTarget.HasDragEndPointOffset())
                            {
                                endPosition += hintTarget.GetDragEndPointOffset();
                            }


                            m_StationDragGesture.position = startPosition;

                            m_StationDragGestureTrail.gameObject.SetActive(true);

                            m_DragStationSequence = DOTween.Sequence();

                            m_DragStationSequence.Append(
                                m_StationDragGesture.DOMove(endPosition, m_StationDragGestureDuration).OnComplete(() =>
                                {
                                    m_StationDragGestureTrail.gameObject.SetActive(false);
                                })
                            );

                            m_DragStationSequence.Append(
                                m_StationDragGesture.DOMove(startPosition, m_StationDragGestureDuration * 0.3f).OnComplete(() =>
                                {
                                    m_StationDragGestureTrail.Clear();
                                    m_StationDragGestureTrail.gameObject.SetActive(true);
                                })
                            );

                            m_DragStationSequence.SetLoops(-1, LoopType.Restart);

                            m_StationDragGesture.gameObject.SetActive(true);

                            return true;
                        }
                    }
                }
            }

            return false;
        } */

        private void StopStationDragGesture()
        {
            m_DragStationSequence.Kill();
            m_DragStationSequence = null;
            m_StationDragGesture.gameObject.SetActive(false);
        }
        #endregion

        public static void InsertHintTarget(SpecificHintTarget specificHintTarget)
        {
            if (s_Instance == null)
            {
                PrintNullInstanceError();
                return;
            }

            if (specificHintTarget.GetHintTargetType() == SpecficHintTargetType.Player)
            {
                if (specificHintTarget.TryGetComponent(out PlayerController player))
                {
                    s_Instance.m_PlayerController = player;
                }
                else
                {
                    Debug.LogWarning(nameof(SpecificHintTarget) + " does not have " + nameof(PlayerController));
                }
            }
            else if (specificHintTarget.GetHintTargetType() == SpecficHintTargetType.ReceptionCounter)
            {
                if (specificHintTarget.TryGetComponent(out CounterTableController counterTable))
                {
                    s_Instance.m_CounterTableController = counterTable;
                }
                else
                {
                    Debug.LogWarning(nameof(SpecificHintTarget) + " does not have " + nameof(CounterTableController));
                }
            }
            else if (specificHintTarget.GetHintTargetType() == SpecficHintTargetType.MainService)
            {
                if (specificHintTarget.TryGetComponent(out MainServiceController mainService))
                {
                    if (!s_Instance.m_MainServiceControllers.Contains(mainService))
                    {
                        s_Instance.m_MainServiceControllers.Add(mainService);
                    }
                }
                else
                {
                    Debug.LogWarning(nameof(SpecificHintTarget) + " does not have " + nameof(MainServiceController));
                }
            }
            /* else if (specificHintTarget.GetHintTargetType() == SpecficHintTargetType.CafeChair)
            {
                if (specificHintTarget.TryGetComponent(out CafeChairController cafeChair))
                {
                    if (!s_Instance.m_CafeChairControllers.Contains(cafeChair))
                    {
                        s_Instance.m_CafeChairControllers.Add(cafeChair);
                    }
                }
                else
                {
                    Debug.LogWarning(nameof(SpecificHintTarget) + " does not have " + nameof(CafeChairController));
                }
            } */
            else
            {
                if (!s_Instance.m_SpecificHintTargets.Contains(specificHintTarget))
                {
                    s_Instance.m_SpecificHintTargets.Add(specificHintTarget);
                }
            }
        }

        #region Events
        private void OnGameEnded()
        {
            StopSpecificHintManager();
        }
        #endregion

        private static void PrintNullInstanceError()
        {
            Debug.LogWarning("Instance of " + nameof(SpecificHintManager) + " is null");
        }
    }

    [Serializable]
    public class SpecificHintCallInfo
    {
        [Header("-Index are inclusive")]
        public int LevelIndexFrom;
        public int LevelIndexTo;

        public float BaseHintDelay;
    }
}
