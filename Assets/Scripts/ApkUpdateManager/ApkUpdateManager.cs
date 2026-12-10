using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using Google.Play.AppUpdate;
using Google.Play.Common;
using Isometric.Sound;

namespace Arc
{
    public class ApkUpdateManager : MonoBehaviour
    {
        private AppUpdateManager m_AppUpdateManager;

        [SerializeField] bool m_StartAutomatically = true;

        [Header("-Invoked when there is no update available.")]
        public UnityEvent OnNoUpdateAvailable;

        [Header("-Invoked when an update attempt fails (or user cancels). Use this to open a blocking popup offering Retry/Quit.")]
        public UnityEvent OnFailedToUpdate;

        [Header("-Invoked when update is available but was not possible to update.")]
        public UnityEvent OnNotAbleToUpdate;

        [Header("---UI---")]
        [SerializeField] PlayDoTweenSequence m_OpeningSequence;
        [SerializeField] PlayDoTweenSequence m_ClosingSequence;
        [SerializeField] GameObject m_AppUpdatePopup;

        private Coroutine m_CheckCoroutine = null;
        private bool m_IsSetupCallSent = false;
        private bool m_IsPopupOpened;


        private void Start()
        {
            if (m_StartAutomatically)
            {
                Setup();
            }
        }

        public void Setup()
        {
            if (m_IsSetupCallSent)
            {
                return;
            }

            m_IsSetupCallSent = true;

            #if UNITY_EDITOR
                        OnNoUpdateAvailable?.Invoke();
                        return;
            #endif

            try
            {
                m_AppUpdateManager = new AppUpdateManager();
                StartCheckForUpdate();
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning($"AppUpdateManager initialization failed: {ex}");
                // Still allow manual retry via UI if desired
            }
        }

        public void OpenPopup()
        {
            m_IsPopupOpened = true;
            SoundManager.PlaySound(SoundType.PopupWhoosh);
            SoundManager.PlaySound(SoundType.SmallWin);
            m_AppUpdatePopup.SetActive(true);
            m_OpeningSequence.PlaySequence();
        }
        public void ClosePopup()
        {
            if(!m_IsPopupOpened)
                return;

            SoundManager.PlaySound(SoundType.PopupWhoosh);
            m_ClosingSequence.PlaySequence();
        }

        public void RetryUpdate()
        {
            StartCheckForUpdate();
        }

        private void StartCheckForUpdate()
        {
            // Avoid stacking coroutines
            if (m_CheckCoroutine != null) StopCoroutine(m_CheckCoroutine);
            m_CheckCoroutine = StartCoroutine(CheckForUpdate());
        }

        private IEnumerator CheckForUpdate()
        {
            if (m_AppUpdateManager == null)
            {
                Debug.LogWarning("AppUpdateManager not initialized.");
                yield break;
            }

            var appUpdateInfoOperation = m_AppUpdateManager.GetAppUpdateInfo();
            yield return appUpdateInfoOperation;

            if (!appUpdateInfoOperation.IsSuccessful)
            {
                Debug.LogWarning("Failed to get AppUpdateInfo.");
                OnNotAbleToUpdate?.Invoke();
                yield break;
            }

            var info = appUpdateInfoOperation.GetResult();

            if (info.UpdateAvailability == UpdateAvailability.UpdateAvailable)
            {
                var options = AppUpdateOptions.ImmediateAppUpdateOptions();

                if (info.IsUpdateTypeAllowed(options))
                {
                    StartCoroutine(StartImmediateUpdate(info, options));
                }
                else
                {
                    OnNotAbleToUpdate?.Invoke();
                    Debug.LogWarning("Not able to update.");
                }
            }
            else
            {
                Debug.Log("No update available.");
                OnNoUpdateAvailable?.Invoke();
            }
        }

        private IEnumerator StartImmediateUpdate(AppUpdateInfo info, AppUpdateOptions options)
        {
            AppUpdateRequest startUpdateRequest = m_AppUpdateManager.StartUpdate(info, options);

            // wait until operation completes
            while (!startUpdateRequest.IsDone)
                yield return null;

            if (startUpdateRequest.Error == AppUpdateErrorCode.ErrorDownloadNotPresent ||
                startUpdateRequest.Error == AppUpdateErrorCode.ErrorUserCanceled ||
                startUpdateRequest.Error == AppUpdateErrorCode.ErrorUpdateFailed)            
            {
                OnFailedToUpdate?.Invoke();
                Debug.LogWarning("Immediate Update failed or was cancelled");
            }
            else if(startUpdateRequest.Error != AppUpdateErrorCode.NoError)
            {
                OnNotAbleToUpdate?.Invoke();
                Debug.LogWarning("Not able to update.");
            }
            else
            {
                Debug.Log("Update flow started successfully.");
            }
        }


        public void OnQuitButton()
        {
            Application.Quit();
        }
    }
}

