using System;
using System.Collections.Generic;
using UnityEngine;
using GoogleMobileAds.Api;
using System.Collections;

public class AdManager : MonoBehaviour
{
    private static AdManager instance;

    [SerializeField] bool initializeAutomatically = true;
    [SerializeField] float delayBetweenAppopen = 3;
    [SerializeField] bool openMaxDebugerOnIntialize = false;
    [SerializeField] bool disableAds = false;

    [Header("---Max Manager----")]
    [SerializeField] MaxAdsManager maxAdsManager;

    [Header("---Admob Manager----")]
    [SerializeField] AdmobManager admobManager;

    private bool isInInitialization = false;

    private DateTime lastTickTime;
    private bool pauseAppOpen;
    private bool firstOpen = false;

    private bool wasShowingBanner = false;
    private MaxSdk.AdViewPosition currentBannerPosition;
    private bool wasShowingRectBanner = false;
    private MaxSdk.AdViewPosition currentBannerRectPosition;

    private bool fullScreenAdLock = false;
    private Coroutine fullScreenAdLockedCoroutine = null;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            lastTickTime = DateTime.UtcNow;
            isInInitialization = false;
            wasShowingBanner = false;
            wasShowingRectBanner = false;
            fullScreenAdLock = false;
            fullScreenAdLockedCoroutine = null;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        if (initializeAutomatically)
        {
            Initialize(null);
        }
    }

    public static bool IsSetInitializeAutomatically()
    {
        if (instance == null)
        {
            PrintNullInstanceError();
            return false;
        }

        return instance.initializeAutomatically;
    }

    /// <param name="onSdkInitialized">First bool if admob is intialized, Second bool if Max is intialized</param>
    public static void Initialize(Action<bool, bool> onSdkInitialized)
    {
        if (instance == null)
        {
            PrintNullInstanceError();
            onSdkInitialized?.Invoke(false, false);
            return;
        }

        if (instance.isInInitialization == true)
        {
            return;
        }

        instance.isInInitialization = true;
        instance.InitializeAdmobSDK((adbob) =>
        {
            instance.InitializeMaxSDK((max) =>
            {
                onSdkInitialized?.Invoke(adbob, max);
                instance.isInInitialization = false;
            });
        });
    }

    /// <param name="onSdkInitialized">First bool if admob is intialized, Second bool if Max is intialized</param>
    /*public static void Initialize(Action<bool, bool> onSdkInitialized)
    {
        if (instance == null)
        {
            PrintNullInstanceError();
            onSdkInitialized?.Invoke(false, false);
            return;
        }

        if (instance.isInInitialization == true)
        {
            return;
        }

        instance.isInInitialization = true;
        instance.InitializeMaxSDK((max) =>
        {
            Debug.Log("Max Initialized");

            bool isAdMobReady = false;
            var adapterStatus = MaxSdk.GetAvailableMediatedNetworks();
            foreach (var adapter in adapterStatus)
            {
                Debug.Log("Adapter Name" + adapter.Name);
                Debug.Log("Adapter InitializationStatus" + adapter.InitializationStatus);
                if (adapter.Name.Contains("AdMob") && adapter.InitializationStatus == MaxSdkBase.InitializationStatus.InitializedSuccess)
                {
                    isAdMobReady = true;
                    break;
                }
            }

            if (!isAdMobReady)
            {
                // ONLY if MAX didn't do it, we do it manually.
                instance.InitializeAdmobSDK((admobSuccess) => 
                {
                    Debug.Log("AdMob Native Initialized");
                    instance.isInInitialization = false;
                    onSdkInitialized?.Invoke(admobSuccess, max);
                });
            }
            else
            {
                Debug.Log("AdMob Ad Loading");
                // Already done by AppLovin!
                instance.isInInitialization = false;
                instance.InitializeedAdmobSDKByMax();
                onSdkInitialized?.Invoke(true, max);
            }
        });
    }*/

    private void InitializeMaxSDK(Action<bool> onMaxSdkInitialized)
    {
        maxAdsManager.Initialize(openMaxDebugerOnIntialize, true, onMaxSdkInitialized);
    }

    private void InitializeAdmobSDK(Action<bool> onAdmobSdkInitialized)
    {
        admobManager.Initialize(onAdmobSdkInitialized);
    }

    private void InitializeedAdmobSDKByMax()
    {
        admobManager.InitializedByMax();
    }

    #region Ads Call
    public static void ShowInterstitial(Action onHidden, Action onFailed)
    {
        if (instance == null)
        {
            PrintNullInstanceError();
            return;
        }

        if (AreAdsRemoved()) return;

        if (instance.disableAds) return;

        if (instance.fullScreenAdLock) return;

        if (instance.maxAdsManager.IsInterstitialReady())
        {
            Debug.Log("----INTERSTITAL AD");
            instance.LockFullScreenAd();
            instance.pauseAppOpen = true;
            instance.HideBannersDuringAd();
            instance.maxAdsManager.ShowInterstitial(null, null,
            () =>
            {
                onHidden?.Invoke();
                instance.StopFullScreenAdLock();
                instance.TryShowBannersAfterAdLoad();
            },
            () =>
            {
                onFailed?.Invoke();
                instance.StopFullScreenAdLock();
                instance.TryShowBannersAfterAdLoad();
            },
            instance.OnMaxRevenuePaidEvent);
        }
        else
        {
            Debug.Log("----INTERSTITAL AD");
            instance.maxAdsManager.TryLoadInterstitia();
            instance.LockFullScreenAd();
            instance.pauseAppOpen = true;
            instance.HideBannersDuringAd();
            instance.admobManager.ShowInterstitial(null, null, () =>
            {
                instance.StopFullScreenAdLock();
                onHidden?.Invoke();
                instance.TryShowBannersAfterAdLoad();
            },
            () =>
            {
                instance.StopFullScreenAdLock();
                onFailed?.Invoke();
                instance.TryShowBannersAfterAdLoad();
            }
            ,instance.OnAdmobRevenuePaidEvent);
        }
    }

    public static void ShowRewardedVideo(Action onReceivedReward, Action onHidden, Action onFailed)
    {
        if (instance == null)
        {
            PrintNullInstanceError();
            return;
        }

        if (instance.fullScreenAdLock) return;

        if (instance.maxAdsManager.IsRewardedAdReady())
        {
            Debug.Log("----REWARDED AD");
            instance.LockFullScreenAd();
            instance.pauseAppOpen = true;
            instance.HideBannersDuringAd();
            instance.maxAdsManager.ShowRewardedVideo(onReceivedReward,
            () =>
            {
                onHidden?.Invoke();
                instance.StopFullScreenAdLock();
                instance.TryShowBannersAfterAdLoad();
            },
            () =>
            {
                onFailed?.Invoke();
                instance.StopFullScreenAdLock();
                instance.TryShowBannersAfterAdLoad();

            },
            instance.OnMaxRevenuePaidEvent);
        }
        else
        {
            Debug.Log("----REWARDED AD");
            instance.maxAdsManager.TryLoadRewardedVideo();
            instance.LockFullScreenAd();
            instance.pauseAppOpen = true;
            instance.HideBannersDuringAd();
            instance.admobManager.ShowRewarded(() =>
            {
                onReceivedReward?.Invoke();
            },
            () =>
            {
                onHidden?.Invoke();
                instance.StopFullScreenAdLock();
                instance.TryShowBannersAfterAdLoad();
            },
            () =>
            {
                onFailed?.Invoke();
                instance.StopFullScreenAdLock();
                instance.TryShowBannersAfterAdLoad();
            },
            instance.OnAdmobRevenuePaidEvent);
        }
    }

    public static void ShowAppOpen(Action onHidden, Action onFailed)
    {
        if (instance == null)
        {
            PrintNullInstanceError();
            return;
        }

        if (AreAdsRemoved()) return;

        if (instance.disableAds) return;
       
        if (instance.fullScreenAdLock) return;


        if (instance.admobManager.CanShowAppOpenAd())
        {
            Debug.Log("----APP OPEN AD");
            instance.LockFullScreenAd();
            instance.pauseAppOpen = true;
            instance.HideBannersDuringAd();
            instance.admobManager.ShowAppOpen(
            () =>
            {
                onHidden?.Invoke();
                instance.StopFullScreenAdLock();
                instance.TryShowBannersAfterAdLoad();
            },
            () =>
            {
                onFailed?.Invoke();
                instance.StopFullScreenAdLock();
                instance.TryShowBannersAfterAdLoad();

            },
            instance.OnAdmobRevenuePaidEvent);
        }
        else if(instance.maxAdsManager.IsAppOpenReady())
        {
            Debug.Log("----APP OPEN AD");
            instance.admobManager.TryLoadAppOpenAd();
            instance.LockFullScreenAd();
            instance.pauseAppOpen = true;
            instance.HideBannersDuringAd();

            instance.maxAdsManager.ShowAppOpen(() =>
            {
                onHidden?.Invoke();
                instance.StopFullScreenAdLock();
                instance.TryShowBannersAfterAdLoad();
            },
            () =>
            {
                onFailed?.Invoke();
                instance.StopFullScreenAdLock();
                instance.TryShowBannersAfterAdLoad();
            },
            instance.OnMaxRevenuePaidEvent);
        }
        else
        {
            instance.admobManager.TryLoadAppOpenAd();
            instance.maxAdsManager.TryLoadAppOpen();
            onFailed?.Invoke();
        }
    }

    public static void ShowBanner(MaxSdk.AdViewPosition bannerPosition)
    {
        if (instance == null)
        {
            PrintNullInstanceError();
            return;
        }

        if (AreAdsRemoved()) return;

        if (instance.disableAds) return;
       
        Debug.Log("----BANNER AD");
        if (instance.admobManager.CanShowBannerAd())
        {
            HideAllBanners();
            instance.wasShowingBanner = true;
            instance.wasShowingRectBanner = false;
            instance.currentBannerPosition = bannerPosition;
            instance.admobManager.ShowBanner(GetRelevantAdPosition(bannerPosition), null, null, instance.OnAdmobRevenuePaidEvent);
        }
        else
        {
            Debug.Log("----BANNER AD");
            instance.admobManager.TryLoadBannerAd();
            HideAllBanners();
            instance.wasShowingBanner = true;
            instance.wasShowingRectBanner = false;
            instance.currentBannerPosition = bannerPosition;
            instance.maxAdsManager.ShowBanner(bannerPosition, instance.OnMaxRevenuePaidEvent);
        }
    }

    public static void HideBanner()
    {
        if (instance == null)
        {
            PrintNullInstanceError();
            return;
        }

        instance.wasShowingBanner = false;
        instance.admobManager.HideBanner();
        instance.maxAdsManager.HideBanner();
    }

    public static void ShowRectBanner(MaxSdkBase.AdViewPosition bannerPosition)
    {
        if (instance == null)
        {
            PrintNullInstanceError();
            return;
        }

        if (AreAdsRemoved())
            return;

        if (instance.disableAds) return;
       
        Debug.Log("----RECT BANNER AD");
        HideAllBanners();
        instance.wasShowingBanner = false;
        instance.wasShowingRectBanner = true;
        instance.currentBannerRectPosition = bannerPosition;
        instance.maxAdsManager.ShowRectBanner(bannerPosition, instance.OnMaxRevenuePaidEvent);
    }

    public static void HideRectBanner() 
    {
        if (instance == null)
        {
            PrintNullInstanceError();
            return;
        }

        instance.wasShowingRectBanner = false;
        instance.maxAdsManager.HideRectBanner(); 
    }

    public static void HideAllBanners()
    {
        if (instance == null)
        {
            PrintNullInstanceError();
            return;
        }

        instance.wasShowingRectBanner = false;
        instance.wasShowingBanner = false;
        instance.maxAdsManager.HideBanner();
        instance.admobManager.HideBanner();
        instance.maxAdsManager.HideRectBanner();
    }


    private void HideBannersDuringAd()
    {
        instance.maxAdsManager.HideBanner();
        instance.admobManager.HideBanner();
        instance.maxAdsManager.HideRectBanner();
    }

    private void TryShowBannersAfterAdLoad()
    {
        if (instance.wasShowingBanner)
        {
            ShowBanner(instance.currentBannerPosition);
        }
        else if (instance.wasShowingRectBanner)
        {
            ShowRectBanner(instance.currentBannerRectPosition);
        }
    }
    #endregion

    #region Debug
    public static void ShowMaxDebugWindow()
    {
        if (instance == null)
        {
            PrintNullInstanceError();
            return;
        }

        instance.maxAdsManager.ShowDebug();
    }
    #endregion

    public static void SetPauseValueOfAppOpen(bool value)
    {
        if (instance == null)
        {
            PrintNullInstanceError();
            return;
        }

        instance.pauseAppOpen = value;
    }

    private void StopFullScreenAdLock()
    {
        fullScreenAdLock = false;
        if (fullScreenAdLockedCoroutine != null)
        {
            StopCoroutine(fullScreenAdLockedCoroutine);
            fullScreenAdLockedCoroutine = null;
        }
    }

    private void LockFullScreenAd()
    {
        StopFullScreenAdLock();
        fullScreenAdLock = true;
        fullScreenAdLockedCoroutine = StartCoroutine(UnlockFullScreenAfterDelay());
    }

    IEnumerator UnlockFullScreenAfterDelay()
    {
        yield return new WaitForSeconds(60);
        fullScreenAdLock = false;
    }


    private void OnApplicationFocus(bool focus)
    {
        if (focus)
        {
            if (!firstOpen)
            {
                firstOpen = true;
                return;
            }

            if (pauseAppOpen)
            {
                Debug.Log("---APP OPEN WAS PAUSED");
                pauseAppOpen = false;
                return;
            }

            if ((DateTime.UtcNow - lastTickTime).TotalSeconds >= delayBetweenAppopen)
            {
                lastTickTime = DateTime.UtcNow;

                ShowAppOpen(null, null);
            }
        }
    }

    private void OnMaxRevenuePaidEvent(MaxSdkBase.AdInfo adInfo)
    {
        Debug.Log($"---MAX SDK On Ad Revenue : {adInfo.Revenue}, {adInfo.AdUnitIdentifier}");
    }

    private void OnAdmobRevenuePaidEvent(AdValue adValue)
    {
        Debug.Log(String.Format("App open ad paid " + adValue.Value + " " + adValue.CurrencyCode));
    }

    public static bool AreAdsRemoved() 
    {
        return PlayerPrefs.GetInt("RemoveAds", 0) == 1;
    }

    private static AdPosition GetRelevantAdPosition(MaxSdk.AdViewPosition adViewPosition)
    {
        switch (adViewPosition)
        {
            case MaxSdk.AdViewPosition.TopLeft:
                return AdPosition.TopLeft;
            case MaxSdk.AdViewPosition.TopCenter:
                return AdPosition.Top;
            case MaxSdk.AdViewPosition.TopRight:
                return AdPosition.TopRight;
            case MaxSdk.AdViewPosition.Centered:
                return AdPosition.Center;
            case MaxSdk.AdViewPosition.CenterLeft:
                return AdPosition.Center;
            case MaxSdk.AdViewPosition.CenterRight:
                return AdPosition.Center;
            case MaxSdk.AdViewPosition.BottomLeft:
                return AdPosition.BottomLeft;
            case MaxSdk.AdViewPosition.BottomCenter:
                return AdPosition.Bottom;
            case MaxSdk.AdViewPosition.BottomRight:
                return AdPosition.BottomRight;
            default:
                return AdPosition.Bottom;
        }
    }

    private static void PrintNullInstanceError()
    {
        Debug.LogWarning("Instance of " + nameof(AdManager) + " is null");
    }
}
