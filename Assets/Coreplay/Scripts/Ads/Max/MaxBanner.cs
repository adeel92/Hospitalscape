using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

public class MaxBanner : MonoBehaviour
{
    [Header("-Leave adUnitId empty if not available")]
#if UNITY_IOS
    [SerializeField] string adUnitId = "";
#else
    [SerializeField] string adUnitId = "";
#endif

    Action<MaxSdk.AdInfo> onBannerAdRevenuePaidEventHandle;

    public void InitializeBannerAds()
    {
        if (IsAdUnitIdEmptyOrNull()) return;

        // Banners are automatically sized to 320×50 on phones and 728×90 on tablets
        // You may call the utility method MaxSdkUtils.isTablet() to help with view sizing adjustments
        var adViewConfiguration = new MaxSdk.AdViewConfiguration(MaxSdk.AdViewPosition.BottomCenter);
        MaxSdk.CreateBanner(adUnitId, adViewConfiguration);

        // Set background color for banners to be fully functional
        MaxSdk.SetBannerBackgroundColor(adUnitId, Color.black);

        MaxSdkCallbacks.Banner.OnAdLoadedEvent += OnBannerAdLoadedEvent;
        MaxSdkCallbacks.Banner.OnAdLoadFailedEvent += OnBannerAdLoadFailedEvent;
        MaxSdkCallbacks.Banner.OnAdClickedEvent += OnBannerAdClickedEvent;
        MaxSdkCallbacks.Banner.OnAdRevenuePaidEvent += OnBannerAdRevenuePaidEvent;
        MaxSdkCallbacks.Banner.OnAdExpandedEvent += OnBannerAdExpandedEvent;
        MaxSdkCallbacks.Banner.OnAdCollapsedEvent += OnBannerAdCollapsedEvent;
    }

    private void OnDestroy()
    {
        MaxSdkCallbacks.Banner.OnAdLoadedEvent -= OnBannerAdLoadedEvent;
        MaxSdkCallbacks.Banner.OnAdLoadFailedEvent -= OnBannerAdLoadFailedEvent;
        MaxSdkCallbacks.Banner.OnAdClickedEvent -= OnBannerAdClickedEvent;
        MaxSdkCallbacks.Banner.OnAdRevenuePaidEvent -= OnBannerAdRevenuePaidEvent;
        MaxSdkCallbacks.Banner.OnAdExpandedEvent -= OnBannerAdExpandedEvent;
        MaxSdkCallbacks.Banner.OnAdCollapsedEvent -= OnBannerAdCollapsedEvent;
    }

    public void ShowBanner(MaxSdk.AdViewPosition bannerPosition, Action<MaxSdk.AdInfo> onBannerAdRevenuePaid)
    {
        if (IsAdUnitIdEmptyOrNull()) return;

        onBannerAdRevenuePaidEventHandle = onBannerAdRevenuePaid;
        MaxSdk.UpdateBannerPosition(adUnitId, bannerPosition);
        MaxSdk.ShowBanner(adUnitId);
    }

    public void HideBanner()
    {
        if (IsAdUnitIdEmptyOrNull()) return;

        MaxSdk.HideBanner(adUnitId);
    }

    private bool IsAdUnitIdEmptyOrNull()
    {
        if (string.IsNullOrEmpty(adUnitId))
        {
            Debug.LogWarning("AdUnitId string is empty");
            return true;
        }
        else
        {
            return false;
        }
    }

    #region Events
    private void OnBannerAdLoadedEvent(string adUnitId, MaxSdk.AdInfo adInfo) { }

    private void OnBannerAdLoadFailedEvent(string adUnitId, MaxSdk.ErrorInfo errorInfo) { }

    private void OnBannerAdClickedEvent(string adUnitId, MaxSdk.AdInfo adInfo) { }

    private void OnBannerAdRevenuePaidEvent(string adUnitId, MaxSdk.AdInfo adInfo) 
    {
        onBannerAdRevenuePaidEventHandle?.Invoke(adInfo);
        onBannerAdRevenuePaidEventHandle = null;
    }

    private void OnBannerAdExpandedEvent(string adUnitId, MaxSdk.AdInfo adInfo) { }

    private void OnBannerAdCollapsedEvent(string adUnitId, MaxSdk.AdInfo adInfo) { }
    #endregion
}
