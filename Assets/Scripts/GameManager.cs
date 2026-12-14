using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using Isometric.Environment;
using Isometric.Player;
using Isometric.Worker;
using Isometric.Customer;
using Isometric.UI;
using Isometric.Cam;
using Isometric.Data;
using Isometric.Sound;
using Isometric.Tutorial;
using Isometric.Environment.Worker;
using CustomVibrations;

namespace Isometric
{
    public class GameManager : MonoBehaviour
    {
        private static GameManager s_Instance;

        private static bool s_HasPlayerNotPlayedAGameYet = false;
        public static bool IsLoadingGameDirectly => s_IsLoadingGameDirectly;
        private static bool s_IsLoadingGameDirectly = false;
        public static bool IsLoadingGameDirecltyViaRestart { get; set; }
        private static bool s_HasLoadedGameDirectly = false;


        private void Awake()
        {
            if (s_Instance == null)
            {
                Application.targetFrameRate = 60;
                s_Instance = this;
            }
        }

        private void Start()
        {
            StartCoroutine(Setup());
        }

        public static IEnumerator Setup()
        {
            if (s_Instance == null)
            {
                PrintNullInstanceError();
                yield break;
            }

            yield return new WaitUntil(() => {return !LoadingUIManager.IsSceneLoadingInProcess();});

            //Order Matters
            AdsController.CheckNoAdsPurchase();
            LevelManager.Setup();
            EnvironmentManager.SetupForMenu();
            EnvironmentCharacterManager.Setup();

            CameraController.SetEnvironemntInteractiblity(false);
            UIManager.Setup();
            
            yield return new WaitUntil(() => {return !LoadingUIManager.IsLoadingScreenActive();});
            
            WorkerManager.SetupForMenu();
            PlayerManager.SetupForMenu();
            AdsController.Setup();

            SoundManager.SetMusic(DataManager.GetBool(SoundCategroy.Music.ToString(), true));
            SoundManager.SetSound(DataManager.GetBool(SoundCategroy.Sound.ToString(), true));
            VibrationManager.SetVibration(DataManager.GetBool(VibrationCategory.Vibration.ToString(), true));

            if (IsLoadingGameDirecltyViaRestart)
            {
                IsLoadingGameDirecltyViaRestart = false;
                s_HasLoadedGameDirectly = true;
                s_IsLoadingGameDirectly = true;

                UIManager.SetupForGameplay();
                SoundManager.PlaySoundFadeIn(SoundType.GameMusic1, 0.3f, true, false);}
            else
            {
                s_IsLoadingGameDirectly = false;
                IsLoadingGameDirecltyViaRestart = false;
                
                UIManager.UIInteractionOff();
                CameraController.Interactability(false);

                CameraController.SetupForMenu(() =>
                {
                    if (!TutorialManager.PlayTutorial(TutorialCallType.BeforeNextUpdatable))
                    {
                        UIManager.CheckNextUpdatable();
                    }
                    else
                    {
                        UIManager.ShowMenu(null);
                        UIManager.UIInteractionOn();
                    }
                });

                SoundManager.StopSound(SoundType.GameMusic1);
                SoundManager.PlaySound(SoundType.MenuMusic1, true, false);

                CoroutineManager.LateAction(() =>
                    {
                        AdsController.ShowInterstitialAd();
                        AdsController.SetShouldShowInterstitialAd(false, -1);
                    }, 0.1f);
            }


            //GameManager.SetupForGameplay();
        }

        public static void SetupForMenu()
        {
            if (s_Instance == null)
            {
                PrintNullInstanceError();
                return;
            }

            //Order Matters
            EnvironmentItemsDisabler.EnableItemsForMenu();
            EnvironmentManager.SetupForMenu();
            PlayerManager.SetupForMenu();
            WorkerManager.SetupForMenu();

            CameraController.Interactability(false);
            CameraController.SetupForMenu(() => 
            {

                CameraController.Interactability(true);
            });
        }

        public static void SetupForGameplay()
        {
            if (s_Instance == null)
            {
                PrintNullInstanceError();
                return;
            }

            s_HasPlayerNotPlayedAGameYet = true;

            //Order Matters
            AdsController.SetSeenRewardedAd(false);
            LevelManager.SetupForGameplay();
            if(!LevelManager.GetHasGameplayUnlockableItemIntro())
                EnvironmentManager.SetupForGameplay();
            CustomerManager.Setup();
            CustomerPatienceManager.Setup();
            PlayerManager.SetupForGameplay();
            WorkerManager.SetupForGameplay();
            CameraController.SetEnvironemntInteractiblity(true);
            SpecificHintManager.Setup();
            

            // SoundManager.StopFadeOut(SoundType.MenuMusic1, 0.3f, false);
            // SoundManager.PlaySoundFadeIn(SoundType.GameMusic1, 0.3f, true, false);

            int level = DataManager.CurrentMapLevelIndex + 1;
            // FirebaseManager.LogEvent("Level_" + level + "_", FirebaseLogType.GameStart);

            if (level == 1 &&
                PlayerPrefs.GetInt(GlobalConstents.NewPlayerMarkedForOnBoardingTesting) == 1)
            {
                GameFirebaseManager.LogEvent("New_Level_" + level + "_", FirebaseLogType.LevelStart);
            }
            else
            {
                GameFirebaseManager.LogEvent("Level_" + level + "_", FirebaseLogType.LevelStart);
            }
        }

        public static void PauseGame()
        {
            if (s_Instance == null)
            {
                PrintNullInstanceError();
                return;
            }

            GlobalEventHolder.OnGameplayPause?.Invoke();

            Time.timeScale = 0;
        }

        public static void UnPauseGame()
        {
            if (s_Instance == null)
            {
                PrintNullInstanceError();
                return;
            }

            GlobalEventHolder.OnGameplayUnause?.Invoke();

            Time.timeScale = 1;
        }

        /// <summary>
        /// Returns true if player has not entered a gane yet in this session
        /// </summary>
        public static bool HasPlayerNotPlayedAGameYet()
        {
            if (s_Instance == null)
            {
                PrintNullInstanceError();
                return false;
            }

            return s_HasPlayerNotPlayedAGameYet;
        }

#if UNITY_EDITOR
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                GameManager.UnPauseGame();
                DOTween.KillAll();
                CoroutineManager.StopAllCoroutine();
                UnityEngine.SceneManagement.SceneManager.LoadScene(gameObject.scene.name);
            }

            if(Input.GetKeyDown(KeyCode.Z))
            {
                Time.timeScale = 1;
            }
            if (Input.GetKeyDown(KeyCode.X))
            {
                Time.timeScale = 2;
            }
            if (Input.GetKeyDown(KeyCode.C))
            {
                Time.timeScale = 4;
            }

            if (Input.GetKeyDown(KeyCode.Q))
            {
                Application.targetFrameRate = 10;
            }
            
            if (Input.GetKeyDown(KeyCode.W))
            {
                Application.targetFrameRate = 60;
            }

            if (Input.GetKeyDown(KeyCode.P))
            {
                if (Time.timeScale > 0)
                {
                    PauseGame();
                }
                else
                {
                    UnPauseGame();
                }
            }
        }
#endif

        private static void PrintNullInstanceError()
        {
            Debug.LogWarning("Instance of " + nameof(GameManager) + " is null");
        }
    }
   
}


namespace Isometric
{
    public enum CurrencyType
    {
        Level, Star, Coin, Gem, Life
    }
}