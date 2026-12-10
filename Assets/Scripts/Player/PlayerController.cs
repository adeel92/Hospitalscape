using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Events;
using NaughtyAttributes;
using Isometric.TaskSystem;
using Isometric.PathSystem;
using Isometric.Environment;
using Isometric.Data;
using Isometric.Sound;
using MoreMountains.NiceVibrations;
using CustomVibrations;

namespace Isometric.Player
{
    public class PlayerController : MonoBehaviour, IEnvironmentInteractable
    {
        [Header("---Setup---")]
        [SerializeField, Expandable] DataPlayer m_Data;
        [SerializeField] TaskTarget m_TaskTarget;
        [SerializeField] PlayerAnimatorController m_AnimatorController;
        [SerializeField] PlayerTrayController m_TrayController;
        [SerializeField] SortingGroup m_SortingGroup;
        [SerializeField] float m_TaskFailureDelay = 1.5f;
        public UnityEvent OnPropertyUpgraded;
        public UnityEvent OnPlayerTasksCanceled;
        public UnityEvent OnSpeedBoosterActivated;
        public UnityEvent OnSpeedBoosterDectivated;
        private string m_DefaultSortingLayer;
        private int m_DefaultSortingOrder;
        private bool m_PauseGreetingReaction = false;
        private Coroutine WaitForGreetingReactionCoroutine = null;
        private Coroutine WaitForNoTaskReactionCoroutine = null;

        [Header("---Paramaters---")]
        [SerializeField] float m_WalkSpeed;
        private float m_DefaultWalkSpeed;
        [SerializeField] int m_HoldingCapacity;
        [SerializeField] float m_WalkBoosterSpeed;
        [SerializeField] List<float> m_GreetingReactionDelays = new();
        [SerializeField] float m_NoTaskReactionDelay = 10f;

        private bool m_IsGameEnding = false;

        public void SetupForMenu()
        {
            if (m_Data.PlayerData.IsUpgraded)
            {
                OnPropertyUpgraded?.Invoke();
                m_Data.PlayerData.IsUpgraded = false;
                m_Data.Save();
            }


            m_HoldingCapacity = m_Data.PlayerData.Capacity[m_Data.PlayerData.CurrentCapacityIndex];
            m_WalkSpeed = m_Data.PlayerData.WalkSpeed[m_Data.PlayerData.CurrentWalkSpeedIndex];

            m_DefaultWalkSpeed = m_WalkSpeed;

            m_TaskTarget.SetPathTraverseSpeed(m_WalkSpeed);
            m_DefaultSortingLayer = m_SortingGroup.sortingLayerName;
            m_DefaultSortingOrder = m_SortingGroup.sortingOrder;
            m_TrayController.Setup(m_HoldingCapacity);
        }

        public void SetupForGameplay()
        {
            if (m_Data.PlayerData.IsUpgraded)
            {
                OnPropertyUpgraded?.Invoke();
                m_Data.PlayerData.IsUpgraded = false;
                m_Data.Save();
            }

            m_HoldingCapacity = m_Data.PlayerData.Capacity[m_Data.PlayerData.CurrentCapacityIndex];
            m_WalkSpeed = m_Data.PlayerData.WalkSpeed[m_Data.PlayerData.CurrentWalkSpeedIndex];

            m_DefaultWalkSpeed = m_WalkSpeed;

            m_TaskTarget.SetPathTraverseSpeed(m_WalkSpeed);
            m_DefaultSortingLayer = m_SortingGroup.sortingLayerName;
            m_DefaultSortingOrder = m_SortingGroup.sortingOrder;
            m_TrayController.Setup(m_HoldingCapacity);

            WaitForGreetingReactionCoroutine = StartCoroutine(WaitForGreetingReaction());
        }

        private void OnEnable()
        {
            m_TaskTarget.OnStartingFirstTask += OnStartingFirstTask;
            m_TaskTarget.OnGoingToNode += OnGoingToNode;
            m_TaskTarget.OnReachedTargetNode += OnReachedTargetNode;
            m_TaskTarget.OnGoingToNodeDistance += OnGoingToNodeDistance;
            m_TaskTarget.OnTaskComplete += OnTaskComplete;
            m_TaskTarget.OnTaskCancled += OnTaskCancled;
            m_TaskTarget.OnTaskImmediatelyCancled += OnTaskCancledImmediately;
            m_TaskTarget.OnNoMoreTasks += OnNoMoreTasks;

            GlobalEventHolder.OnWaitressSpeedBooster += OnManagerSpeedBooster;
            GlobalEventHolder.OnInstanceOrderFillBooster += RemoveAllNonThrowableDataConsumables;
            GlobalEventHolder.OnGameWon += OnGameWon;
            GlobalEventHolder.OnGameLost += OnGameLost;
            GlobalEventHolder.OnTaskAssigned += OnTaskAssigned;
        }

        private void OnDisable()
        {
            m_TaskTarget.OnStartingFirstTask -= OnStartingFirstTask;
            m_TaskTarget.OnGoingToNode -= OnGoingToNode;
            m_TaskTarget.OnReachedTargetNode -= OnReachedTargetNode;
            m_TaskTarget.OnGoingToNodeDistance -= OnGoingToNodeDistance;
            m_TaskTarget.OnTaskComplete -= OnTaskComplete;
            m_TaskTarget.OnTaskCancled -= OnTaskCancled;
            m_TaskTarget.OnTaskImmediatelyCancled -= OnTaskCancledImmediately;
            m_TaskTarget.OnNoMoreTasks -= OnNoMoreTasks;

            GlobalEventHolder.OnWaitressSpeedBooster -= OnManagerSpeedBooster;
            GlobalEventHolder.OnInstanceOrderFillBooster -= RemoveAllNonThrowableDataConsumables;
            GlobalEventHolder.OnGameWon -= OnGameWon;
            GlobalEventHolder.OnGameLost -= OnGameLost;
            GlobalEventHolder.OnTaskAssigned -= OnTaskAssigned;
        }

        private IEnumerator WaitForGreetingReaction()
        {
            if(m_GreetingReactionDelays != null && m_GreetingReactionDelays.Count > 0)
            {
                while (true)
                {
                    if (!m_PauseGreetingReaction)
                    {
                        m_AnimatorController.PlayHappyWave();
                    }
                    float delay = m_GreetingReactionDelays[UnityEngine.Random.Range(0, m_GreetingReactionDelays.Count)];
                    yield return new WaitForSeconds(delay);
                }
            }
        }
        private IEnumerator WaitForNoTaskReaction(float initialDelay)
        {
            yield return new WaitForSeconds(initialDelay);
            while (true)
            {
                yield return new WaitForSeconds(m_NoTaskReactionDelay);
                m_AnimatorController.PlayNeutralWave();
            }
        }

        public void PauseGreetingReaction()
        {
            m_PauseGreetingReaction = true;
        }
        public void UnpauseGreetingReaction()
        {
            m_PauseGreetingReaction = false;
        }

        private void OnStartingFirstTask()
        {
            GlobalEventHolder.OnPlayerStartedMoving?.Invoke();
            if(WaitForGreetingReactionCoroutine != null)
            {
                StopCoroutine(WaitForGreetingReactionCoroutine);
                WaitForGreetingReactionCoroutine = null;
            }
        }

        private void OnGoingToNode(PathNode node1, PathNode node2)
        {
            if (node1.TryGetComponent(out PathNodeDirection nodeDirection))
            {
                PathDirection direction = nodeDirection.GetDirection(node2);
                m_AnimatorController.PlayWalkAnimation(direction, m_WalkSpeed);
            }

            if (node2.TryGetComponent(out SortingGroup sortingGroup))
            {
                m_SortingGroup.sortingLayerName = sortingGroup.sortingLayerName;
                m_SortingGroup.sortingOrder = sortingGroup.sortingOrder;
            }
            else if (node2.TryGetComponent(out PathNodeSortingInfo sortingInfo))
            {
                if (sortingInfo.GetSortingLayer(node1) != null)
                {
                    m_SortingGroup.sortingLayerName = sortingInfo.GetSortingLayer(node1);
                }

                if (sortingInfo.GetOrderInLayer(node1) != null)
                {
                    m_SortingGroup.sortingOrder = (int)sortingInfo.GetOrderInLayer(node1);
                }
            }
            else
            {
                m_SortingGroup.sortingLayerName = m_DefaultSortingLayer;
                m_SortingGroup.sortingOrder = m_DefaultSortingOrder;
            }
        }

        private void OnGoingToNodeDistance(float distance)
        {
            GlobalEventHolder.OnPlayerWalkDistance?.Invoke(Mathf.RoundToInt(distance));
        }

        private void OnReachedTargetNode(PathNode node, bool isNextTaskRunning)
        {
            if (isNextTaskRunning == false)
            {
                m_AnimatorController.PlayIdle();
            }
        }


        private float OnTaskComplete(TaskResult taskResult)
        {
            if (taskResult == TaskResult.Success)
            {
                return 0;
            }
            else
            {
                m_AnimatorController.PlayWhatCanIdo();
                return m_TaskFailureDelay;
            }
        }

        private void OnTaskCancled()
        {
            OnPlayerTasksCanceled?.Invoke();
        }

        private void OnTaskCancledImmediately()
        {
            if (m_IsGameEnding == false)
            {
                OnPlayerTasksCanceled?.Invoke();
                m_AnimatorController.PlayIdle();
                /* if (m_TaskTarget.GetCurrentNode() != null && m_TaskTarget.GetCurrentNode().TryGetComponent(out PlayerIdleMarker idleMarker))
                {
                    m_AnimatorController.PlayIdleRight();
                }
                else
                {
                    m_AnimatorController.PlayIdle();
                } */
            }
        }


        private void OnNoMoreTasks()
        {
            GlobalEventHolder.OnPlayerStopMoving?.Invoke();
            m_AnimatorController.PlayIdle();
            if(WaitForNoTaskReactionCoroutine != null)
            {
                StopCoroutine(WaitForNoTaskReactionCoroutine);
                WaitForNoTaskReactionCoroutine = null;
            }
            WaitForNoTaskReactionCoroutine = StartCoroutine(WaitForNoTaskReaction(0f));
        }


        private void OnManagerSpeedBooster(bool on)
        {
            if (on == true)
            {
                OnSpeedBoosterActivated?.Invoke();
                m_WalkSpeed = m_WalkBoosterSpeed;
                m_TaskTarget.SetPathTraverseSpeed(m_WalkSpeed);
                PathTraverserExtension.SetTargetSpeed(transform, m_WalkSpeed);
            }
            else
            {
                OnSpeedBoosterDectivated?.Invoke();
                m_WalkSpeed = m_DefaultWalkSpeed;
                m_TaskTarget.SetPathTraverseSpeed(m_WalkSpeed);
                PathTraverserExtension.SetTargetSpeed(transform, m_WalkSpeed);
            }
        }

        private void OnTaskAssigned()
        {
            if(WaitForNoTaskReactionCoroutine != null)
            {
                StopCoroutine(WaitForNoTaskReactionCoroutine);
                WaitForNoTaskReactionCoroutine = null;
            }
            SoundManager.PlaySound(SoundType.TaskAssigned);
            VibrationManager.Play(HapticType.GameplayInteractableItemTap);
        }

        private void OnGameWon()
        {
            m_IsGameEnding = true;

            GlobalEventHolder.OnCurrentTaskTargetCancleImmediately?.Invoke();
            if(WaitForGreetingReactionCoroutine != null)
            {
                StopCoroutine(WaitForGreetingReactionCoroutine);
                WaitForGreetingReactionCoroutine = null;
            }
            if(WaitForNoTaskReactionCoroutine != null)
            {
                StopCoroutine(WaitForNoTaskReactionCoroutine);
                WaitForNoTaskReactionCoroutine = null;
            }

            SoundManager.PlaySound(SoundType.GirlYay);
            m_AnimatorController.PlayHappyWon();
            VibrationManager.Play(HapticType.LevelWonReaction);
        }

        private void OnGameLost()
        {
            m_IsGameEnding = true;

            GlobalEventHolder.OnCurrentTaskTargetCancleImmediately?.Invoke();
            if(WaitForGreetingReactionCoroutine != null)
            {
                StopCoroutine(WaitForGreetingReactionCoroutine);
                WaitForGreetingReactionCoroutine = null;
            }
            if(WaitForNoTaskReactionCoroutine != null)
            {
                StopCoroutine(WaitForNoTaskReactionCoroutine);
                WaitForNoTaskReactionCoroutine = null;
            }

            SoundManager.PlaySound(SoundType.BeforeGameLost);
            SoundManager.PlaySound(SoundType.GirlOhNo);
            m_AnimatorController.PlaySadLost();
            VibrationManager.Play(HapticType.LevelLostReaction);
        }

        #region Helper
        public bool HasTasks()
        {
            if (m_TaskTarget != null)
            {
                return m_TaskTarget.HasTasks();
            }
            else
            {
                return false;
            }
        }

        public bool HasItemOnTray(DataConsumable dataConsumable)
        {
            return m_TrayController.HasItem(dataConsumable.Key);
        }

        public bool HasTrayCapacity()
        {
            return m_TrayController.HasCapacity();
        }
        #endregion

        #region Station Interactable
        public void ShowOutOfCapacityHint()
        {
            if (!m_TrayController.HasCapacity())
            {
                GlobalEventHolder.OnHintByKey?.Invoke(Tutorial.HintKey.TrayOutOfSpace);
                VibrationManager.Play(HapticType.TaskFailConsumableHint);
            }
        }

        public bool CanCarryItem()
        {
            return m_TrayController.HasCapacity();
        }

        public Tuple<bool, int> GetDataConsumable(DataConsumable dataConsumable)
        {
            if (m_TrayController.HasItem(dataConsumable.Key))
            {
                SoundManager.PlaySound(SoundType.ItemDropFromTray);
                VibrationManager.Play(HapticType.DropItem);
                return m_TrayController.RemoveItem(dataConsumable.Key);
            }
            else
            {
                return new Tuple<bool, int>(false, 0);
            }
        }

        public bool SendDataConsumable(DataConsumable dataConsumable, int itemCost)
        {
            if (m_TrayController.HasCapacity())
            {
                SoundManager.PlaySound(SoundType.ItemPickForTray);
                VibrationManager.Play(HapticType.PickItem);
                m_TrayController.AddItem(dataConsumable.Key, dataConsumable.ConsumableTrayPrefab, dataConsumable.IsThrowable, itemCost);
                GlobalEventHolder.OnTrayItemPicked?.Invoke(dataConsumable);
                return true;
            }
            else
            {
                return false;
            }
        }
        public bool SendDataConsumable(DataConsumable dataConsumable, CustomerFirstOrderInfo firstOrder, int itemCost)
        {
            if (m_TrayController.HasCapacity())
            {
                SoundManager.PlaySound(SoundType.ItemPickForTray);
                m_TrayController.AddItem(dataConsumable.Key, dataConsumable.ConsumableTrayPrefab, dataConsumable.IsThrowable, firstOrder, itemCost);
                return true;
            }
            else
            {
                return false;
            }
        }

        public void RemoveAllDataConsumables()
        {
            // SoundManager.PlaySound(SoundType.TaskInteractions);
            m_TrayController.RemoveAllItem();
        }
        public void RemoveAllThrowableDataConsumables()
        {
            // SoundManager.PlaySound(SoundType.TaskInteractions);
            m_TrayController.RemoveAllThrowableItem();
        }
        public void RemoveAllNonThrowableDataConsumables()
        {
            // SoundManager.PlaySound(SoundType.TaskInteractions);
            m_TrayController.RemoveAllNonThrowableItem();
        }

        public void HideAllVisibleDataConsumables(float duration)
        {
            m_TrayController.HideAllThrowableItems(duration);
        }

        public void EngageInteractable(PathDirection direction)
        {
            // SoundManager.PlaySound(SoundType.TaskInteractions);
            m_AnimatorController.PlayWorkAnimation(direction);
        }

        public bool IsCarryingAnyThrowableDataConsumable()
        {
            return m_TrayController.HasThrowableItem();
        }
        public bool IsCarryingAnyDataConsumable()
        {
            return !m_TrayController.IsEmpty();
        }
        #endregion
    }
}
