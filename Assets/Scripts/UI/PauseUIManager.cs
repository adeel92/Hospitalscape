using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using Arc;
using Isometric.Data;
using Isometric.Sound;
using TMPro;
using CustomVibrations;
using Isometric.Environment;
using Isometric.Cam;

namespace Isometric.UI
{
    public class PauseUIManager : UIPopupBase
    {
        [SerializeField] GameObject m_Popup;

        [Header("---Pause---")]
        [SerializeField] GameObject m_PausePopup;
        [SerializeField] PlayDoTweenSequence m_PauseOpeningSequence; 
        [SerializeField] PlayDoTweenSequence m_PauseClosingSequence;
        [Space, SerializeField] TextMeshProUGUI m_MapNameText;
        [SerializeField] TextMeshProUGUI m_LevelText;
        [Space, SerializeField] GameObject m_SoundOffObj;
        [SerializeField] GameObject m_MusicOffObj;
        [SerializeField] GameObject m_VibrationOffObj;
        [SerializeField] SlideButtonUI m_SoundSideButton;
        [SerializeField] SlideButtonUI m_MusicSideButton;
        [SerializeField] SlideButtonUI m_VibrationSideButton;
        [Space, SerializeField] GameObject m_PauseButtonObj;
        [SerializeField] PlayDoTweenSequence m_PauseButtonOpeningSequence; 
        [SerializeField] PlayDoTweenSequence m_PauseButtonClosingSequence;
        private bool m_IsSoundOn;
        private bool m_IsMusicOn;
        private bool m_IsVibrationOn;

        [Header("---Quit Warning---")]
        [SerializeField] GameObject m_QuitWarningPopup;
        [SerializeField] PlayDoTweenSequence m_QuitWarningOpeningSequence;
        [SerializeField] PlayDoTweenSequence m_QuitWarningClosingSequence;

        [Header("---Restart Warning---")]
        [SerializeField] GameObject m_RestartWarningPopup;
        [SerializeField] PlayDoTweenSequence m_RestartWarningOpeningSequence;
        [SerializeField] PlayDoTweenSequence m_RestartWarningClosingSequence;

        public override void Setup() {}

        public void SetupForGameplay()
        {
            m_MapNameText.text = DataManager.GetCurrentMapName();
            m_LevelText.text = "Level " + (DataManager.CurrentMapLevelIndex + 1).ToString();
            m_IsSoundOn = DataManager.GetBool(SoundCategroy.Sound.ToString(), true);
            m_IsMusicOn = DataManager.GetBool(SoundCategroy.Music.ToString(), true);
            m_IsVibrationOn = DataManager.GetBool(VibrationCategory.Vibration.ToString(), true);
            m_SoundOffObj.SetActive(!m_IsSoundOn);
            m_MusicOffObj.SetActive(!m_IsMusicOn);
            m_VibrationOffObj.SetActive(!m_IsVibrationOn);
            SetupToggleButtons();
            m_Popup.SetActive(true);
        }

        private void SetupToggleButtons()
        {
            if(m_IsSoundOn)
            {
                m_SoundSideButton.SetOn(false);
            }
            else
            {
                m_SoundSideButton.SetOff(false);
            }

            if (m_IsMusicOn)
            {
                m_MusicSideButton.SetOn(false);
            }
            else
            {
                m_MusicSideButton.SetOff(false);
            }

            if (m_IsVibrationOn)
            {
                m_VibrationSideButton.SetOn(false);
            }
            else
            {
                m_VibrationSideButton.SetOff(false);
            }
        }

        #region  Pause Popup
        public override void OpenPopup(Action onComplete)
        {
            UIManager.CameraEnvironmentInteractionOff();
            UIManager.UIInteractionOff();
            UIManager.PauseGame();
            m_PausePopup.SetActive(true);
            m_PauseOpeningSequence.PlaySequence(() =>
            {
                UIManager.UIInteractionOn();
                onComplete?.Invoke();
            });
        }

        public override void ClosePopup(Action onComplete)
        {
            UIManager.UIInteractionOff();
            m_PauseClosingSequence.PlaySequence(() =>
            {
                m_PausePopup.SetActive(false);
                UIManager.UIInteractionOn();
                UIManager.CameraEnvironmentInteractionOn();
                UIManager.UnPauseGame();
                onComplete?.Invoke();
            });
        }

        public void ShowPauseButton(Action onComplete)
        {
            m_PauseButtonObj.SetActive(true);
            m_PauseButtonOpeningSequence.PlaySequence(() =>
            {
                onComplete?.Invoke();
            });
        }
        public void HidePauseButton(Action onComplete)
        {
            m_PauseButtonClosingSequence.PlaySequence(() =>
            {
                m_PauseButtonObj.SetActive(false);
                onComplete?.Invoke();
            });
        }
        
        public void OnPauseButton()
        {
            GlobalEventHolder.OnPlayerStopMoving?.Invoke();
            OpenPopup(null);
        }

        public void OnGoToMenuButton()
        {
            OpenQuitWarningPopup();
        }

        public void OnRestartLevel()
        {
            GameManager.IsLoadingGameDirecltyViaRestart = true;
            OpenRestartWarningPopup();
        }

        public void OnUnPauseButton()
        {
            ClosePopup(null);
        }

        public void ToggleSound()
        {
            SoundManager.PlaySound(SoundType.ButtonSwitch);
            m_IsSoundOn = !m_IsSoundOn;
            m_SoundOffObj.SetActive(!m_IsSoundOn);
            SoundManager.SetSound(m_IsSoundOn);
            DataManager.SetBool(SoundCategroy.Sound.ToString(), m_IsSoundOn);
        }
        public void ToggleMusic()
        {
            SoundManager.PlaySound(SoundType.ButtonSwitch);
            m_IsMusicOn = !m_IsMusicOn;
            m_MusicOffObj.SetActive(!m_IsMusicOn);
            SoundManager.SetMusic(m_IsMusicOn);
            DataManager.SetBool(SoundCategroy.Music.ToString(), m_IsMusicOn);
        }
        public void ToggleVibration()
        {
            SoundManager.PlaySound(SoundType.ButtonSwitch);
            m_IsVibrationOn = !m_IsVibrationOn;
            m_VibrationOffObj.SetActive(!m_IsVibrationOn);
            VibrationManager.SetVibration(m_IsVibrationOn);
            DataManager.SetBool(VibrationCategory.Vibration.ToString(), m_IsVibrationOn);
        }
        #endregion

        #region Quit Warning Popup
        public void OnWarningQuitButton()
        {
            int levelNumber = DataManager.CurrentMapLevelIndex + 1;
            GameFirebaseManager.LogEvent("Level_" + levelNumber + "_", FirebaseLogType.LevelLeft);
            // FirebaseManager.LogEvent("Level_" + levelNumber + "_", FirebaseLogType.GameLeft);

            if (HeartTimeCurrencyCounter.HasHeartTimeCurrency() == false)
            {
                if (DataManager.HeartCurrency > 0)
                {
                    HeartCurrencyUIController.CheckLastTimeSaved();
                    DataManager.HeartCurrency--;
                }
            }

            HeartCurrencyUIController.SetValueForShouldBeMinusOne(false);

            DataManager.SaveData();
            UIManager.RestartGame();
        }

        public void OnQuitCancledButton()
        {
            CloseQuitWarningPopup();
        }

        public void OpenQuitWarningPopup()
        {
            UIManager.CameraEnvironmentInteractionOff();
            UIManager.UIInteractionOff();
            m_QuitWarningPopup.SetActive(true);
            m_QuitWarningOpeningSequence.PlaySequence(() =>
            {
                UIManager.UIInteractionOn();
            });
        }

        public void CloseQuitWarningPopup()
        {
            UIManager.UIInteractionOff();
            m_QuitWarningClosingSequence.PlaySequence(() =>
            {
                m_QuitWarningPopup.SetActive(false);
                UIManager.UIInteractionOn();
            });
        }
        #endregion

        #region Restart Warning Popup
        public void OnWarningRestartButton()
        {
            int levelNumber = DataManager.CurrentMapLevelIndex + 1;
            GameFirebaseManager.LogEvent("Level_" + levelNumber + "_", FirebaseLogType.LevelRestart);
            // FirebaseManager.LogEvent("Level_" + levelNumber + "_", FirebaseLogType.GameLeft);

            if (HeartTimeCurrencyCounter.HasHeartTimeCurrency() == false)
            {
                if (DataManager.HeartCurrency > 0)
                {
                    HeartCurrencyUIController.CheckLastTimeSaved();
                    DataManager.HeartCurrency--;
                }
            }

            HeartCurrencyUIController.SetValueForShouldBeMinusOne(false);

            DataManager.SaveData();
            UIManager.RestartGame(() =>
            {
                EnvironmentItemsDisabler.DisableItemsForGameplay();
                CameraController.SetupForGameplay(null);
                CameraController.Interactability(false);
            });
        }

        public void OnRestartCancledButton()
        {
            GameManager.IsLoadingGameDirecltyViaRestart = false;
            CloseRestartWarningPopup();
        }

        public void OpenRestartWarningPopup()
        {
            UIManager.CameraEnvironmentInteractionOff();
            UIManager.UIInteractionOff();
            m_RestartWarningPopup.SetActive(true);
            m_RestartWarningOpeningSequence.PlaySequence(() =>
            {
                UIManager.UIInteractionOn();
            });
        }

        public void CloseRestartWarningPopup()
        {
            UIManager.UIInteractionOff();
            m_RestartWarningClosingSequence.PlaySequence(() =>
            {
                m_RestartWarningPopup.SetActive(false);
                UIManager.UIInteractionOn();
            });
        }
        #endregion
    }
}
