using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

public class MaxRewarded : MonoBehaviour
{
    [Header("-Leave adUnitId empty if not available")]
#if UNITY_IOS
    [SerializeField] string adUnitId = "";
#else // UNITY_ANDROID
    [SerializeField] string adUnitId = "";
#endif

    private Action onReceivedRewardHandle = null;
    private Action onFailedToDisplayHandle = null;
    private Action onAdHiddenEventHandle = null;
    private Action<MaxSdkBase.AdInfo> onAdRevenuePaidEventHandle = null;


    int retryAttempt;

    public void InitializeRewardedAds()
    {
        if (IsAdUnitIdEmptyOrNull()) return;

        // Attach callback
        MaxSdkCallbacks.Rewarded.OnAdLoadedEvent += OnRewardedAdLoadedEvent;
        MaxSdkCallbacks.Rewarded.OnAdLoadFailedEvent += OnRewardedAdLoadFailedEvent;
        MaxSdkCallbacks.Rewarded.OnAdDisplayedEvent += OnRewardedAdDisplayedEvent;
        MaxSdkCallbacks.Rewarded.OnAdClickedEvent += OnRewardedAdClickedEvent;
        MaxSdkCallbacks.Rewarded.OnAdHiddenEvent += OnRewardedAdHiddenEvent;
        MaxSdkCallbacks.Rewarded.OnAdDisplayFailedEvent += OnRewardedAdFailedToDisplayEvent;
        MaxSdkCallbacks.Rewarded.OnAdReceivedRewardEvent += OnRewardedAdReceivedRewardEvent;
        MaxSdkCallbacks.Rewarded.OnAdRevenuePaidEvent += OnRewardedAdRevenuePaidEvent;

        // Load the first rewarded ad
        LoadRewardedAd();
    }

    private void OnDestroy()
    {
        MaxSdkCallbacks.Rewarded.OnAdLoadedEvent -= OnRewardedAdLoadedEvent;
        MaxSdkCallbacks.Rewarded.OnAdLoadFailedEvent -= OnRewardedAdLoadFailedEvent;
        MaxSdkCallbacks.Rewarded.OnAdDisplayedEvent -= OnRewardedAdDisplayedEvent;
        MaxSdkCallbacks.Rewarded.OnAdClickedEvent -= OnRewardedAdClickedEvent;
        MaxSdkCallbacks.Rewarded.OnAdHiddenEvent -= OnRewardedAdHiddenEvent;
        MaxSdkCallbacks.Rewarded.OnAdDisplayFailedEvent -= OnRewardedAdFailedToDisplayEvent;
        MaxSdkCallbacks.Rewarded.OnAdReceivedRewardEvent -= OnRewardedAdReceivedRewardEvent;
        MaxSdkCallbacks.Rewarded.OnAdRevenuePaidEvent -= OnRewardedAdRevenuePaidEvent;

    }

    public void LoadRewardedAd()
    {
        if (IsAdUnitIdEmptyOrNull()) return;

        MaxSdk.LoadRewardedAd(adUnitId);
    }

    public void ShowRewardedAd(Action onReceivedReward, Action onAdHidden, Action onFailedToDisplay, Action<MaxSdkBase.AdInfo> onAdRevenuePaid)
    {
        if (IsAdUnitIdEmptyOrNull()) return;

        if (MaxSdk.IsRewardedAdReady(adUnitId))
        {
            onReceivedRewardHandle = onReceivedReward;
            onAdHiddenEventHandle = onAdHidden;
            onFailedToDisplayHandle = onFailedToDisplay;
            onAdRevenuePaidEventHandle = onAdRevenuePaid;
            MaxSdk.ShowRewardedAd(adUnitId);
        }
        else
        {
            LoadRewardedAd();
            onFailedToDisplay?.Invoke();
        }
    }

    public bool IsRewardedAdReady()
    {
        if (IsAdUnitIdEmptyOrNull()) return false;

        return MaxSdk.IsRewardedAdReady(adUnitId);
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
    private void OnRewardedAdLoadedEvent(string adUnitId, MaxSdk.AdInfo adInfo)
    {
        // Rewarded ad is ready for you to show. MaxSdk.IsRewardedAdReady(adUnitId) now returns 'true'.

        // Reset retry attempt
        retryAttempt = 0;
    }

    private void OnRewardedAdLoadFailedEvent(string adUnitId, MaxSdk.ErrorInfo errorInfo)
    {
        // Rewarded ad failed to load
        // AppLovin recommends that you retry with exponentially higher delays, up to a maximum delay (in this case 64 seconds).

        retryAttempt++;
        double retryDelay = Math.Pow(2, Math.Min(6, retryAttempt));

        Invoke(nameof(LoadRewardedAd), (float)retryDelay);
    }

    private void OnRewardedAdDisplayedEvent(string adUnitId, MaxSdk.AdInfo adInfo) 
    { 
    
    }

    private void OnRewardedAdFailedToDisplayEvent(string adUnitId, MaxSdk.ErrorInfo errorInfo, MaxSdk.AdInfo adInfo)
    {
        // Rewarded ad failed to display. AppLovin recommends that you load the next ad.
        LoadRewardedAd();
        onFailedToDisplayHandle?.Invoke();
        onFailedToDisplayHandle = null;
    }

    private void OnRewardedAdClickedEvent(string adUnitId, MaxSdk.AdInfo adInfo) 
    { 
    }

    private void OnRewardedAdHiddenEvent(string adUnitId, MaxSdk.AdInfo adInfo)
    {
        // Rewarded ad is hidden. Pre-load the next ad
        LoadRewardedAd();
        onAdHiddenEventHandle?.Invoke();
        onAdHiddenEventHandle = null;
    }

    private void OnRewardedAdReceivedRewardEvent(string adUnitId, MaxSdk.Reward reward, MaxSdk.AdInfo adInfo)
    {
        // The rewarded ad displayed and the user should receive the reward.
        onReceivedRewardHandle?.Invoke();
        onReceivedRewardHandle = null;
    }

    private void OnRewardedAdRevenuePaidEvent(string adUnitId, MaxSdk.AdInfo adInfo)
    {
        onAdRevenuePaidEventHandle?.Invoke(adInfo);
        onAdRevenuePaidEventHandle = null;
    }
    #endregion
}
