using System;
using System.Collections;
using System.Collections.Generic;
using GoogleMobileAds.Api;
using UnityEngine;

public class AdmobManager : MonoBehaviour
{
    [SerializeField] AdmobInterstitial interstitial;
    [SerializeField] AdmobRewarded rewarded;
    [SerializeField] AdmobAppOpen appOpen;
    [SerializeField] AdmobBanner banner;

    private bool initializationSucceded = false;
    private bool isInIntialization = false;
    private bool loadAdsAfterIntilization = false;
    private bool hasAlreadyLoaded = false;

    public void Initialize(Action<bool> onSdkInitialized)
    {
        if (initializationSucceded) 
        {
            onSdkInitialized?.Invoke(true);
            return; 
        }
        if (isInIntialization)
        {
            onSdkInitialized?.Invoke(false);
            return;
        }

        isInIntialization = true;

        MobileAds.Initialize((InitializationStatus initstatus) =>
        {
            if (initstatus == null)
            {
                Debug.LogError("Google Mobile Ads initialization failed.");
                onSdkInitialized?.Invoke(false);
                isInIntialization = false;
                initializationSucceded = false;
                return;
            }

            Debug.Log("Google Mobile Ads initialization complete.");
            onSdkInitialized?.Invoke(true);

            loadAdsAfterIntilization = true;
            isInIntialization = false;
            initializationSucceded = true;
        });
    }

    public void InitializedByMax()
    {
        if (initializationSucceded == false) return;
        if (hasAlreadyLoaded == false) return;

        initializationSucceded = true;
        hasAlreadyLoaded = true;
        Debug.Log("Loading ads");
        appOpen.LoadAd();
        interstitial.LoadAd();
        rewarded.LoadAd();
        banner.LoadAd();
    }

    private void Update()
    {
        if (hasAlreadyLoaded == false &&
            loadAdsAfterIntilization)
        {
            loadAdsAfterIntilization = false;
            hasAlreadyLoaded = true;
            Debug.Log("Loading ads");
            appOpen.LoadAd();
            interstitial.LoadAd();
            rewarded.LoadAd();
            banner.LoadAd();
        }
    }

    #region App Open
    public void ShowAppOpen(Action onAdHidden, Action onAdDisplayFailed, Action<AdValue> onAdRevenuePaid)
    {
        if (initializationSucceded == false)
        {
            onAdDisplayFailed?.Invoke();
            return;
        }

        if (AdManager.AreAdsRemoved()) 
        {
            onAdDisplayFailed?.Invoke();
            return; 
        }
       
        appOpen.ShowAd(onAdHidden, onAdDisplayFailed, onAdRevenuePaid);
    }

    public bool CanShowAppOpenAd()
    {
        if (initializationSucceded == false)
        {
            return false;
        }
        return appOpen.CanShowAd();
    }

    public void TryLoadAppOpenAd()
    {
        if (initializationSucceded == false)
        {
            return;
        }

        appOpen.LoadAd();
    }
    #endregion

    #region Interstitial
    public void ShowInterstitial(Action onDisplayed, Action onClicked, Action onHidden, Action onAdFailedToDisplay, Action<AdValue> onAdRevenuePaid)
    {
        if (initializationSucceded == false)
        {
            onAdFailedToDisplay?.Invoke();
            return;
        }

        if (AdManager.AreAdsRemoved())
        {
            onAdFailedToDisplay?.Invoke();
            return;
        }

        interstitial.ShowAd(onDisplayed, onClicked, onHidden, onAdFailedToDisplay, onAdRevenuePaid);
    }

    public bool CanShowInterstitialAd()
    {
        if (initializationSucceded == false)
        {
            return false;
        }

        return interstitial.CanShowAd();
    }

    public void TryLoadInterstitialAd()
    {
        if (initializationSucceded == false)
        {
            return;
        }

        interstitial.LoadAd();
    }
    #endregion

    #region Rewarded
    public void ShowRewarded(Action onReceivedReward, Action onAdHidden, Action onFailedToDisplay, Action<AdValue> onAdRevenuePaid)
    {
        if (initializationSucceded == false)
        {
            onFailedToDisplay?.Invoke();
            return;
        }

        rewarded.ShowAd(onReceivedReward, onAdHidden, onFailedToDisplay, onAdRevenuePaid);
    }

    public bool CanShowRewardedAd()
    {
        if (initializationSucceded == false)
        {
            return false;
        }
        return rewarded.CanShowAd();
    }

    public void TryLoadRewardedAd()
    {
        if (initializationSucceded == false)
        {
            return;
        }

        rewarded.LoadAd();
    }
    #endregion

    #region Banner
    public void ShowBanner(AdPosition adPosition, Action onAdHidden, Action onAdDisplayFailed, Action<AdValue> onAdRevenuePaid)
    {
        if (initializationSucceded == false)
        {
            onAdDisplayFailed?.Invoke();
            return;
        }

        if (AdManager.AreAdsRemoved())
        {
            return;
        }

        banner.ShowAd(adPosition, onAdHidden, onAdDisplayFailed, onAdRevenuePaid);
    }

    public void HideBanner()
    {
        if (!initializationSucceded) return;

        banner.HideAd();
    }

    public bool CanShowBannerAd()
    {
        if (initializationSucceded == false)
        {
            return false;
        }
        return banner.CanShowAd();
    }

    public void TryLoadBannerAd()
    {
        if (initializationSucceded == false)
        {
            return;
        }
        
        banner.LoadAd();
    }
    #endregion
}