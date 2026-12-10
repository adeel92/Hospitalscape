
using System;
using System.Collections;
using Arc;
using Isometric.Sound;
using Isometric.Tutorial;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Isometric.UI
{
    public class InternetUIManager : MonoBehaviour
    {
        private static InternetUIManager s_Instance;

        [Header("---Settings---")]
        [SerializeField] bool m_StopGameOnNoInternet = true;
        [SerializeField] float m_InternetCheckInterval = 2f;

        [Header("---UI---")]
        [SerializeField] PlayDoTweenSequence m_OpeningSequence;
        [SerializeField] PlayDoTweenSequence m_ClosingSequence;
        [SerializeField] GameObject m_InternetPopup;

        [SerializeField] UnityEvent m_OnInternetAvailable;
        [SerializeField] UnityEvent m_OnInternetNotAvailable;

        private bool m_IsPopupOpened;
        private bool m_IsInternetStatusInitialized;
        private bool m_IsInternetAvailable;
        private Coroutine m_InternetCheckRoutine;

        private void Awake()
        {
            if (s_Instance != this)
            {
                s_Instance = this;
            }
        }

        private void Start()
        {
            if (s_Instance != this || !m_StopGameOnNoInternet)
                return;

            CheckInternetStatus();

            m_InternetCheckRoutine = StartCoroutine(InternetCheckRoutine());
        }

        private IEnumerator InternetCheckRoutine()
        {
            while (true)
            {
                yield return new WaitForSecondsRealtime(m_InternetCheckInterval);

                CheckInternetStatus();
            }
        }

        public static bool IsInternetAvailable()
        {
            if (s_Instance == null)
            {
                PrintNullInstanceError();
                return true;
            }

            if (!s_Instance.m_StopGameOnNoInternet || TutorialManager.IsInTutorial())
            {
                return true;
            }

            return Application.internetReachability != NetworkReachability.NotReachable;
        }

        public void CheckInternetStatus()
        {
            bool isAvailable = IsInternetAvailable();

            if (m_IsInternetStatusInitialized && m_IsInternetAvailable == isAvailable)
                return;

            m_IsInternetStatusInitialized = true;
            m_IsInternetAvailable = isAvailable;

            if (m_IsInternetAvailable)
            {
                ClosePopup(null);
                Time.timeScale = 1f;
                m_OnInternetAvailable?.Invoke();
            }
            else
            {
                OpenPopup(null);
                Time.timeScale = 0f;
                m_OnInternetNotAvailable?.Invoke();
            }
        }

        private void OpenPopup(Action onComplete)
        {
            m_IsPopupOpened = true;
            SoundManager.PlaySound(SoundType.PopupWhoosh);
            SoundManager.PlaySound(SoundType.NoNetworkPopup);
            m_InternetPopup.SetActive(true);
            m_OpeningSequence.PlaySequence(() =>
            {
                onComplete?.Invoke();
            });
        }
        private void ClosePopup(Action onComplete)
        {
            if(!m_IsPopupOpened)
                return;

            SoundManager.PlaySound(SoundType.PopupWhoosh);
            m_ClosingSequence.PlaySequence(() =>
            {
                onComplete?.Invoke();
                m_InternetPopup.SetActive(false);
                m_IsPopupOpened = false;
            });
        }

        private void OnDestroy()
        {
            if (s_Instance == this)
                s_Instance = null;
        }

        private static void PrintNullInstanceError()
        {
            Debug.LogWarning("Instance of " + nameof(InternetUIManager) + " is null");
        }
    }
}