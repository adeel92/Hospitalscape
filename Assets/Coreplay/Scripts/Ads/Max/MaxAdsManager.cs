using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MaxAdsManager : MonoBehaviour
{
    [SerializeField] MaxInterstitial maxInterstitial;
    [SerializeField] MaxRewarded maxRewarded;
    [SerializeField] MaxAppOpen maxAppOpen;
    [SerializeField] MaxBanner maxBanner;
    [SerializeField] MaxMrec maxMrec;

    private bool InitializationSucceded;
    private bool isInIntialization = false;

    public void Initialize(bool openMaxDebugerOnIntialize, bool userConsent, Action<bool> onSdkInitialized)
    {
        if (InitializationSucceded)
        {
            onSdkInitialized?.Invoke(false);
            return;
        }

        if(isInIntialization) 
        {
            onSdkInitialized?.Invoke(false);
            return;
        }
        isInIntialization = true;

        MaxSdk.SetHasUserConsent(userConsent);
        MaxSdkCallbacks.OnSdkInitializedEvent += (MaxSdkBase.SdkConfiguration sdkConfiguration) =>
        {
            InitializationSucceded = true;
            isInIntialization = false;

            maxInterstitial.InitializeInterstitialAds();
            maxRewarded.InitializeRewardedAds();
            maxAppOpen.InitializeAppOpenAds();
            maxBanner.InitializeBannerAds();
            maxMrec.InitializeMRecAds();

            if (openMaxDebugerOnIntialize)
            {
                MaxSdk.ShowMediationDebugger();
            }

            onSdkInitialized?.Invoke(true);
        };

        MaxSdk.InitializeSdk();
    }

    #region Interstitial
    public void ShowInterstitial(Action onDisplayed, Action onClicked, Action onHidden, Action onAdFailedToDisplay, Action<MaxSdkBase.AdInfo> onAdRevenuePaid)
    {
        if (!InitializationSucceded) 
        {
            onAdFailedToDisplay?.Invoke();
            return; 
        }

        if (AdManager.AreAdsRemoved())
        {
            onAdFailedToDisplay?.Invoke();
            return;
        }

        maxInterstitial.ShowInterstitial(onDisplayed, onClicked, onHidden, onAdFailedToDisplay, onAdRevenuePaid);
    }

    public void TryLoadInterstitia()
    {
        if (!InitializationSucceded) return;

        maxInterstitial.LoadInterstitial();
    }

    public bool IsInterstitialReady()
    {
        if (!InitializationSucceded) return false;

        return maxInterstitial.IsInterstitialReady();
    }
    #endregion

    #region Rewarded
    public void ShowRewardedVideo(Action onReceivedReward, Action onAdHidden, Action onFailedToDisplay, Action<MaxSdkBase.AdInfo> onAdRevenuePaid)
    {
        if (!InitializationSucceded) 
        {
            onFailedToDisplay?.Invoke();
            return; 
        }

        maxRewarded.ShowRewardedAd(onReceivedReward, onAdHidden, onFailedToDisplay, onAdRevenuePaid);
    }

    public void TryLoadRewardedVideo()
    {
        if (!InitializationSucceded) return;

        maxRewarded.LoadRewardedAd();
    }

    public bool IsRewardedAdReady()
    {
        if (!InitializationSucceded) return false;

        return maxRewarded.IsRewardedAdReady();
    }
    #endregion

    #region Appopen
    public void ShowAppOpen(Action onAdHidden, Action onAdDisplayFailed, Action<MaxSdkBase.AdInfo> onAdRevenuePaid)
    {
        if (!InitializationSucceded)
        {
            onAdDisplayFailed?.Invoke();
            return; 
        }

        if (AdManager.AreAdsRemoved())
        {
            onAdDisplayFailed?.Invoke();
            return;
        }

        maxAppOpen.ShowAppOpen(onAdHidden, onAdDisplayFailed, onAdRevenuePaid);
    }

    public void TryLoadAppOpen()
    {
        if (!InitializationSucceded) return;

        maxAppOpen.LoadAppOpen();
    }

    public bool IsAppOpenReady()
    {
        if (!InitializationSucceded) return false;

        return maxAppOpen.IsAppOpenReady();
    }
    #endregion

    #region Banner
    public void ShowBanner(MaxSdk.AdViewPosition bannerPosition, Action<MaxSdk.AdInfo> onBannerAdRevenuePaid)
    {
        if (!InitializationSucceded) return;

        if (AdManager.AreAdsRemoved())
        {
            return;
        }

        maxBanner.ShowBanner(bannerPosition, onBannerAdRevenuePaid);
    }

    public void HideBanner()
    {
        if (!InitializationSucceded) return;

        maxBanner.HideBanner();
    }
    #endregion

    #region RectBanner
    public void ShowRectBanner(MaxSdk.AdViewPosition bannerPosition, Action<MaxSdk.AdInfo> onBannerAdRevenuePaid)
    {
        if (!InitializationSucceded) return;

        if (AdManager.AreAdsRemoved())
        {
            return;
        }

        maxMrec.ShowMRec(bannerPosition, onBannerAdRevenuePaid);
    }

    public void HideRectBanner()
    {
        if (!InitializationSucceded) return;

        maxMrec.HideBanner();
    }
    #endregion

    #region Debug
    public void ShowDebug()
    {
        if (!InitializationSucceded) return;

        MaxSdk.ShowMediationDebugger();
    }
    #endregion
}
