using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using NaughtyAttributes;
using Arc;
using Isometric.Data;
using Isometric.Sound;
using UnityEngine.Events;

namespace Isometric.UI
{
    public class DailyRewardUIManager : UIPopupBase, IUIPopupOpenAsNextUpdatable
    {
        static bool s_HasShownInThisSession = false;

        [Header("---Setup---")]
        [SerializeField] GameObject m_Popup;
        /* [SerializeField] Animator m_PopupBackgroundAnimator;
        [SerializeField] string m_PopupBackgroundAnimatorOpeningState;
        [SerializeField] string m_PopupBackgroundAnimatorClosingState;
        [SerializeField] string m_PopupBackgroundAnimatorRewardState;
        [SerializeField] Animator m_PopupGiftAnimator;
        [SerializeField] string m_PopupGiftAnimatorOpeningState;
        [SerializeField] string m_PopupGiftAnimatorClosingState;
        [SerializeField] string m_PopupGiftAnimatorRewardState;
        [SerializeField] string m_PopupGiftAnimatorIdleTrigger; */
        [SerializeField] float m_GiftOpenRewardDelay;
        /* [SerializeField] ParticleSystem m_AuraEffect;
        [SerializeField] ParticleSystem m_CollectRewardEffect; */
        [SerializeField] int m_PopupEnableAfterLevelIndex;
        
        [Space]
        [SerializeField] UnityEvent m_OnRewardClaimed;
        [SerializeField] UnityEvent m_OnRewardShown;
        [SerializeField] UnityEvent m_OnRewardCollected;
        
        [Space]
        [SerializeField] PlayDoTweenSequence m_OpeningSequence;
        [SerializeField] PlayDoTweenSequence m_ClosingSequence;

        [Space]
        [SerializeField] GameObject m_DailyRewardTimerHolder;
        [SerializeField] TextMeshProUGUI m_DailyRewardTimerText;
        [SerializeField] GameObject m_RewardVideoButton;
        [SerializeField] GameObject m_RewardFreeButton;

        [Space]
        [SerializeField] Vector2 m_RewardCoinTextOffset;

        [Header("---First Reward---")]
        [SerializeField] string m_FirstRewardKey;
        [SerializeField] int m_CoinFirstReward;

        [Header("---Daily Delay---")]
        [SerializeField] float m_RewardDelayInSeconds;


        [Header("---Rewards---")]
        [SerializeField] string m_DailyRewardKey;
        [SerializeField] List<DailyReward> m_DailyRewards;

        bool m_ShowAsUpdatable = false;

        bool m_IsTimerRunning = false;
        Coroutine m_TimerRoutine = null;

        public override void Setup()
        {
            if (DataManager.GetBool(m_FirstRewardKey, false) == false)
            {
                ShowRewardCollectableUI();
                return;
            }
            else
            {
                long nextRewardTime = long.Parse(DataManager.GetString(m_DailyRewardKey, "0"));

                if (nextRewardTime == 0)
                {
                    // Create new timer
                    long nextTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds() + (long)m_RewardDelayInSeconds;
                    DataManager.SetString(m_DailyRewardKey, nextTime.ToString());
                    DataManager.SaveData();

                    ShowTimerUI();
                    StopTimerCorotine();
                    m_TimerRoutine = StartCoroutine(TimerRoutine());
                }
                else
                {
                    long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

                    if (now >= nextRewardTime)
                    {
                        // Timer already finished
                        ShowRewardCollectableUI();
                    }
                    else
                    {
                        // Timer still running
                        ShowTimerUI();
                        StopTimerCorotine();
                        m_TimerRoutine = StartCoroutine(TimerRoutine());
                    }
                }
            }
        }

        public override void OpenPopup(Action onComplete)
        {
            s_HasShownInThisSession = true;
            m_ShowAsUpdatable = false;

            SoundManager.PlaySound(SoundType.PopupWhoosh);
            m_Popup.SetActive(true);
            m_OpeningSequence.PlaySequence(() =>
            {
                onComplete?.Invoke();
            });

            int level = DataManager.CurrentMapLevelIndex + 1;
            GameFirebaseManager.LogEvent("Level_" + level + "_", FirebaseLogType.DailyRewardPopupOpen);

            /* GlobalFunctions.AddCallbackAtTheEndOfAnimation(this,
                m_PopupBackgroundAnimator,
                m_PopupBackgroundAnimatorOpeningState,
                1,
                () =>
                {
                    m_AuraEffect.Play();
                    onComplete?.Invoke();
                }); */
        }

        public void OpenPopup(Action onComplete, bool showAsUpdatable)
        {
            s_HasShownInThisSession = true;
            m_ShowAsUpdatable = showAsUpdatable;

            SoundManager.PlaySound(SoundType.PopupWhoosh);
            m_Popup.SetActive(true);
            m_OpeningSequence.PlaySequence(() =>
            {
                onComplete?.Invoke();
            });

            /* GlobalFunctions.AddCallbackAtTheEndOfAnimation(this,
                m_PopupBackgroundAnimator,
                m_PopupBackgroundAnimatorOpeningState,
                1,
                () =>
                {
                    m_AuraEffect.Play();
                    onComplete?.Invoke();
                }); */
        }

        public override void ClosePopup(Action onComplete)
        {
            SoundManager.PlaySound(SoundType.PopupWhoosh);

            m_ClosingSequence.PlaySequence(() =>
            {
                onComplete?.Invoke();
                m_Popup.SetActive(false);
            });
            // m_AuraEffect.Clear();
            // m_AuraEffect.Stop();

            int level = DataManager.CurrentMapLevelIndex + 1;
            GameFirebaseManager.LogEvent("Level_" + level + "_", FirebaseLogType.DailyRewardPopupClose);

            /* m_PopupGiftAnimator.Play(m_PopupGiftAnimatorClosingState);
            GlobalFunctions.PlayAnimationWithCallbackUpdate(this,
                m_PopupBackgroundAnimator,
                m_PopupBackgroundAnimatorClosingState, () =>
                {
                    onComplete?.Invoke();
                    m_Popup.SetActive(false);
                }); */
        }

        public bool IsPopupEnabled()
        {
            int levelIndex = DataManager.CurrentMapLevelIndex;

            if (levelIndex >= m_PopupEnableAfterLevelIndex)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool ShouldShowInQueue()
        {
            return IsPopupEnabled() && !s_HasShownInThisSession;
        }

        public bool CanShowFreeReward()
        {
            return IsPopupEnabled() && !DataManager.GetBool(m_FirstRewardKey, false) && !s_HasShownInThisSession;
        }

        private void ShowRewardCollectableUI()
        {
            m_RewardFreeButton.SetActive(true);
            m_RewardVideoButton.SetActive(false);
            m_DailyRewardTimerHolder.SetActive(false);
        }

        private void ShowTimerUI()
        {
            m_RewardFreeButton.SetActive(false);
            m_RewardVideoButton.SetActive(true);
            m_DailyRewardTimerHolder.SetActive(true);
        }

        private void StopTimerCorotine()
        {
            if (m_TimerRoutine != null)
            {
                StopCoroutine(m_TimerRoutine);
                m_TimerRoutine = null;
            }
        }

        private IEnumerator TimerRoutine()
        {
            m_IsTimerRunning = true;

            while (m_IsTimerRunning)
            {
                long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                long nextTime = long.Parse(DataManager.GetString(m_DailyRewardKey, "0"));

                long remaining = nextTime - now;

                if (remaining <= 0)
                {
                    // Timer finished
                    m_IsTimerRunning = false;
                    ShowRewardCollectableUI();
                    yield break;
                }

                // Update countdown text
                TimeSpan ts = TimeSpan.FromSeconds(remaining);
                //m_DailyRewardTimerText.text = GlobalFunctions.FormatSmartDurationShort(ts.Seconds);
                //m_DailyRewardTimerText.text = $"{ts.Hours:D2}h {ts.Minutes:D2}m {ts.Seconds:D2}s";
                if (ts.Hours > 0)
                {
                    m_DailyRewardTimerText.text = $"{ts.Hours}h {ts.Minutes:D2}m {ts.Seconds:D2}s";
                }
                else if (ts.Minutes > 0)
                {
                    m_DailyRewardTimerText.text = $"{ts.Minutes}m {ts.Seconds:D2}s";
                }
                else
                {
                    m_DailyRewardTimerText.text = $"{ts.Seconds}s";
                }
                yield return new WaitForSecondsRealtime(1f);
            }
        }


        public void OnFreeRewardButton()
        {
            if (DataManager.GetBool(m_FirstRewardKey, false) == false)
            {
                DataManager.SetBool(m_FirstRewardKey, true);
                DataManager.SaveAllData();

                m_RewardFreeButton.SetActive(false);


                UIManager.UIInteractionOff();

                m_OnRewardClaimed?.Invoke();
                // SoundManager.PlaySound(SoundType.TrumpetReward);

                // m_PopupGiftAnimator.Play(m_PopupGiftAnimatorRewardState);
                // m_PopupBackgroundAnimator.Play(m_PopupBackgroundAnimatorRewardState);

                DataManager.CoinCurrency += m_CoinFirstReward;
                DataManager.SaveData();

                CoroutineManager.LateActionRealTime(() =>
                {
                    // m_CollectRewardEffect.Play();
                    m_OnRewardShown?.Invoke();

                    SoundManager.PlaySound(SoundType.MediumReward);
                    UIManager.SetRewardCollectionPopupMessage("Tap to Collect!", RewardCollectionTextPoistion.FarDownMiddle);
                    UIManager.OpenRewardCollectionPopup(m_CoinFirstReward, null,
                        null, null, null, null,
                        false,
                        m_RewardCoinTextOffset,
                        RewardCollectionTextStyle.Orange1,
                        true,
                        null,
                        () =>
                        {
                            SoundManager.PlaySound(SoundType.Reward);
                        },
                        () =>
                        {
                            // m_PopupGiftAnimator.SetTrigger(m_PopupGiftAnimatorIdleTrigger);
                            m_OnRewardCollected?.Invoke();
                            Setup();
                        });
                }, m_GiftOpenRewardDelay);
            }
            else
            {
                long nextTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds() + (long)m_RewardDelayInSeconds;
                DataManager.SetString(m_DailyRewardKey, nextTime.ToString());
                DataManager.SaveData();

                m_RewardFreeButton.SetActive(false);

                GiveDailyReward();
            }
        }

        public void OnVideoReward()
        {
            AdManager.ShowRewardedVideo(() =>
            {
                m_RewardVideoButton.SetActive(false);
                GiveDailyReward();
                int level = DataManager.CurrentMapLevelIndex + 1;
                GameFirebaseManager.LogEvent("Level_" + level + "_", FirebaseLogType.RewardedAdCall);
            }, null, null);
        }

        private void GiveDailyReward()
        {
            DailyReward dailyReward = m_DailyRewards[UnityEngine.Random.Range(0, m_DailyRewards.Count)];

            if (dailyReward != null)
            {
                int? coins = null;
                int? gems = null;

                if (dailyReward.HasCoinReward)
                {
                    coins = dailyReward.CoinReward;
                    DataManager.CoinCurrency += dailyReward.CoinReward;
                }

                if (dailyReward.HasGemReward)
                {
                    gems = dailyReward.GemReward;
                    DataManager.GemCurrency += dailyReward.GemReward;
                }


                DataManager.SaveData();

                m_OnRewardClaimed?.Invoke();
                // SoundManager.PlaySound(SoundType.TrumpetReward);
                // m_PopupGiftAnimator.Play(m_PopupGiftAnimatorRewardState);
                // m_PopupBackgroundAnimator.Play(m_PopupBackgroundAnimatorRewardState);

                UIManager.UIInteractionOff();
                CoroutineManager.LateActionRealTime(() =>
                {
                    // m_CollectRewardEffect.Play();
                    m_OnRewardShown?.Invoke();

                    SoundManager.PlaySound(SoundType.MediumReward);
                    UIManager.SetRewardCollectionPopupMessage("Tap to Collect!", RewardCollectionTextPoistion.FarDownMiddle);
                    UIManager.OpenRewardCollectionPopup(coins, gems,
                        null, null, null, null,
                        false,
                        m_RewardCoinTextOffset,
                        RewardCollectionTextStyle.Orange1,
                        true,
                        null,
                        () =>
                        {
                            SoundManager.PlaySound(SoundType.Reward);
                        },
                        () =>
                        {
                            // m_PopupGiftAnimator.SetTrigger(m_PopupGiftAnimatorIdleTrigger);
                            m_OnRewardCollected?.Invoke();
                            Setup();
                        });
                }, m_GiftOpenRewardDelay);


            }
            else
            {
                Debug.LogWarning("No Rewards Found");
            }
        }

        public void OnCloseButton()
        {
            if (m_ShowAsUpdatable)
            {
                UIManager.ClosePopupAsNextUpdatable<DailyRewardUIManager>();
            }
            else
            {
                UIManager.ClosePopup<DailyRewardUIManager>();
            }
        }

        [ContextMenu("SetFirstRewardKey")]
        public void SetFirstRewardKey()
        {
            DataManager.SetBool(m_FirstRewardKey, true);
            DataManager.SaveData();
        }
    }

    [Serializable]
    public class DailyReward
    {
        public bool HasCoinReward;
        [AllowNesting, NaughtyAttributes.ShowIf(nameof(HasCoinReward))]
        public int CoinReward;
        public bool HasGemReward;
        [AllowNesting, NaughtyAttributes.ShowIf(nameof(HasGemReward))]
        public int GemReward;
    }
}
