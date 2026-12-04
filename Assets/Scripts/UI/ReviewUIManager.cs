using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.Networking;
using TMPro;
using NaughtyAttributes;
using Arc;
using Isometric.Data;
using Isometric.Sound;

namespace Isometric.UI
{
    public class ReviewUIManager : MonoBehaviour
    {
        static bool s_HasShownThisSession = false;

        [Serializable]
        private class StarRatingInfo
        {
            public Button StarButton;
            public GameObject StarImage; 
            [HideInInspector] public int StarIndex;
        }

        [Header("---Setup---")]
        [SerializeField] GameObject m_Popup;
        [SerializeField] PlayDoTweenSequence m_OpeningSequence;
        [SerializeField] PlayDoTweenSequence m_ClosingSequence;
        [SerializeField] int m_ReteUsGemReward;
        [SerializeField] TextMeshProUGUI m_ReteUsGemRewardText;

        [SerializeField] List<StarRatingInfo> m_StarsRatingInfo;
        [SerializeField, ReadOnly] int m_CurrentRating = 0;
        [SerializeField] int m_DefaultRating = 0;
        [SerializeField] int m_CutOffRatingPoint;
        [SerializeField] string m_RatingKey;
        [SerializeField] string m_HasUserClickedOnRatingKey;
        [SerializeField] string m_HasShowRatingInThisLevelKey;
        [SerializeField] UnityEvent OnDeafultRating;
        [SerializeField] UnityEvent OnLessThanCutOffRating;
        [SerializeField] UnityEvent OnMoreThanOrEqualtoCutOffRating;
        [SerializeField] int m_ShowFirstAfterLevelIndex;
        [SerializeField] int m_ShowAtMultipleOfLevel;

        [Header("---Links---")]
        [SerializeField] string m_FeedbackEmail = "support@example.com"; // your email
        //[SerializeField] string m_FeedbackEmailBody = "I would like to share my experience and feedback regarding Restaurant Diner:";
        [SerializeField] string m_PlayStoreURL = "https://play.google.com/store/apps/details?id=com.fizzyplay.restaurant.diner.happy.cooking.dash.story"; // your Play Store link

        bool m_ShouldShow = false;

        bool m_ShowAsUpdatable = false;

        public void Setup()
        {
            for (int i = 0; i < m_StarsRatingInfo.Count; i++)
            {
                StarRatingInfo info = m_StarsRatingInfo[i];
                info.StarIndex = i + 1;

                info.StarButton.onClick.AddListener(() => SetRatingForStar(info.StarIndex));
            }

            m_CurrentRating = DataManager.GetInt(m_RatingKey, m_DefaultRating);
            SetupRatingForStar(m_CurrentRating);

            m_ReteUsGemRewardText.text = "+" + m_ReteUsGemReward;

            int levelIndex = DataManager.CurrentMapLevelIndex;
            if (m_ShowFirstAfterLevelIndex < levelIndex &&
                !DataManager.GetBool(m_HasUserClickedOnRatingKey, false))
            {
                if (((1 + levelIndex) % (m_ShowAtMultipleOfLevel) == 0)
                    && DataManager.GetInt(m_HasShowRatingInThisLevelKey, 0) != (1 + levelIndex))
                {
                    m_ShouldShow = true;
                    DataManager.SetInt(m_HasShowRatingInThisLevelKey, (1 + levelIndex));
                }
                else
                {
                    m_ShouldShow = false;
                }

                /*if (m_CurrentRating == m_DefaultRating
                    && ((1 + levelIndex) % (m_ShowAtMultipleOfLevel) == 0)
                    && DataManager.GetInt(m_HasShowRatingInThisLevelKey, 0) != (1 + levelIndex))
                {
                    m_ShouldShow = true;
                    DataManager.SetInt(m_HasShowRatingInThisLevelKey, (1 + levelIndex));
                }
                else if (m_CurrentRating < m_CutOffRatingPoint
                    && ((1 + levelIndex) % (m_ShowAtMultipleOfLevel) == 0)
                    && DataManager.GetInt(m_HasShowRatingInThisLevelKey, 0) != (1 + levelIndex))
                {
                    m_ShouldShow = true;
                    DataManager.SetInt(m_HasShowRatingInThisLevelKey, (1 + levelIndex));
                }
                else
                {
                    m_ShouldShow = false;
                }*/
            }
            else
            {
                m_ShouldShow = false;
            }

            DataManager.SaveData();
        }

        public void OpenPopup(Action OnComplete)
        {
            s_HasShownThisSession = true;

            SoundManager.PlaySound(SoundType.PopupWhoosh);
            m_Popup.SetActive(true);
            m_OpeningSequence.PlaySequence(() =>
            {
                OnComplete?.Invoke();
            });
        }

        public void OpenPopup(Action OnComplete, bool showAsUpdatable)
        {
            s_HasShownThisSession = true;
            m_ShowAsUpdatable = showAsUpdatable;

            SoundManager.PlaySound(SoundType.PopupWhoosh);
            m_Popup.SetActive(true);
            m_OpeningSequence.PlaySequence(() =>
            {
                OnComplete?.Invoke();
            });
        }

        public void ClosePopup(Action OnComplete)
        {
            SoundManager.PlaySound(SoundType.PopupWhoosh);
            m_ClosingSequence.PlaySequence(() =>
            {
                m_Popup.SetActive(false);
                OnComplete?.Invoke();
            });
        }

        public void SetupRatingForStar(int rating)
        {
            if (rating < 0 || rating > m_StarsRatingInfo.Count)
            {
                Debug.LogWarning("Rating value is out of bounds");
                return;
            }

            m_CurrentRating = rating;
            UpdateStarVisuals(m_CurrentRating);

            DataManager.SetInt(m_RatingKey, m_CurrentRating);
            DataManager.SaveData();

            if (m_CurrentRating == m_DefaultRating)
            {
                OnDeafultRating?.Invoke();
            }
            else if (m_CurrentRating < m_CutOffRatingPoint)
            {
                OnLessThanCutOffRating?.Invoke();
            }
            else
            {
                OnMoreThanOrEqualtoCutOffRating?.Invoke();
            }
        }

        public void SetRatingForStar(int rating)
        {
            if (rating < 0 || rating > m_StarsRatingInfo.Count)
            {
                Debug.LogWarning("Rating value is out of bounds");
                return;
            }

            m_CurrentRating = rating;
            UpdateStarVisuals(m_CurrentRating);

            DataManager.SetInt(m_RatingKey, m_CurrentRating);
            DataManager.SaveData();

            if (m_CurrentRating == m_DefaultRating)
            {
                OnDeafultRating?.Invoke();
            }
            else if (m_CurrentRating < m_CutOffRatingPoint)
            {
                OnLessThanCutOffRating?.Invoke();
            }
            else
            {
                OnMoreThanOrEqualtoCutOffRating?.Invoke();
            }


            int level = DataManager.CurrentMapLevelIndex + 1;
            GameFirebaseManager.LogEvent("Level_" + level + "_", FirebaseLogType.ReviewRating, "_" + rating);
        }

        private void UpdateStarVisuals(int rating)
        {
            for (int i = 0; i < m_StarsRatingInfo.Count; i++)
            {
                StarRatingInfo info = m_StarsRatingInfo[i];
                if (info.StarIndex <= rating)
                {
                    info.StarImage.SetActive(true);
                }
                else
                {
                    info.StarImage.SetActive(false);
                }
            }
        }

        public void OnCloseButton()
        {
            /* if (m_ShowAsUpdatable)
            {
                UIManager.CloseReviewPopupAsNextUpdatable();
            }
            else
            {
                UIManager.CloseReviewPopup();
            } */
        }

        public void OnFeedbackButton()
        {
            /*DataManager.SetBool(m_HasUserClickedOnFeedbackOrRatingKey, true);
            DataManager.SaveData();

            string subject = UnityWebRequest.EscapeURL("Feedback for your game");
            string body = UnityWebRequest.EscapeURL("Hi,\n\nI would like to share my feedback:\n");
            string mailto = $"mailto:{m_FeedbackEmail}?subject={subject}&body={body}";
            Application.OpenURL(mailto);

            if (m_ShowAsUpdatable)
            {
                UIManager.CloseReviewPopupAsNextUpdatable();
            }
            else
            {
                UIManager.CloseReviewPopup();*/
            /*}*/

            string subject = Uri.EscapeDataString("Game Feedback");

            string deviceInfo = "\n\n___________________\n" +
                                "Please Do Not Modify This\n\n" +
                                $"Version: {Application.version}\n" +
                                $"Device Name: {SystemInfo.deviceName}\n" +
                                $"Model: {SystemInfo.deviceModel}\n" +
                                $"OS: {SystemInfo.operatingSystem}\n" +
                                $"Resolution: {Screen.width} x {Screen.height} @ {Screen.currentResolution.refreshRateRatio.value:F0}Hz\n" +
                                $"RAM: {SystemInfo.systemMemorySize}\n" +
                                $"Level: {DataManager.CurrentMapLevelIndex + 1}\n" +
                                "_________________________\n";

            string defaultUserMessage = "\n"; // Space left for user to type above the info
            string fullBody = defaultUserMessage + deviceInfo;

            string body = Uri.EscapeDataString(fullBody);
            string mailto = $"mailto:{m_FeedbackEmail}?subject={subject}&body={body}";

            Application.OpenURL(mailto);



            /*string subject = Uri.EscapeDataString("Feedback for your game");
            string body = Uri.EscapeDataString("Hi,\n\n" + m_FeedbackEmailBody + "\n");

            string mailto = $"mailto:{m_FeedbackEmail}?subject={subject}&body={body}";

            Application.OpenURL(mailto);*/

            /* if (m_ShowAsUpdatable)
            {
                UIManager.CloseReviewPopupAsNextUpdatable();
            }
            else
            {
                UIManager.CloseReviewPopup();
            } */

            //DataManager.SetBool(m_HasUserClickedOnFeedbackOrRatingKey, true);
            DataManager.SaveData();
        }

        public void OnRatingToGooglePlayButton()
        {
            DataManager.SetBool(m_HasUserClickedOnRatingKey, true);
            DataManager.SaveData();

            Application.OpenURL(m_PlayStoreURL);

            DataManager.GemCurrency += m_ReteUsGemReward;
            DataManager.SaveData();

            int? gems = m_ReteUsGemReward;

            UIManager.SetRewardCollectionPopupMessage("Tap to Collect!", RewardCollectionTextPoistion.FarDownMiddle);
            UIManager.OpenRewardCollectionPopup(null, gems, null, null, null, null, null, () =>
            {
                SoundManager.PlaySound(SoundType.BigReward);
            }, () => 
            {
                /* if (m_ShowAsUpdatable)
                {
                    UIManager.CloseReviewPopupAsNextUpdatable();
                }
                else
                {
                    UIManager.CloseReviewPopup();
                } */
            });

        }

        public bool ShouldShowPopup()
        {
            return !s_HasShownThisSession && m_ShouldShow;
        }
    }
}