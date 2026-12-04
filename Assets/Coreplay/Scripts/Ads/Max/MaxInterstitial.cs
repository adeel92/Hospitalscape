using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MaxInterstitial : MonoBehaviour
{
    [Header("-Leave adUnitId empty if not available")]
#if UNITY_IOS
    [SerializeField] string adUnitId = "";
#else
    [SerializeField] string adUnitId = "";
#endif

    private Action onDisplayedEventHandle = null;
    private Action onClickedEventHandle = null;
    private Action onHiddenEventHandle = null;
    private Action onAdFailedToDisplayEventHandle = null;
    private Action<MaxSdkBase.AdInfo> onAdRevenuePaidEventHandle = null;

    private int retryAttempt;

    public void InitializeInterstitialAds()
    {
        if (IsAdUnitIdEmptyOrNull()) return;

        // Attach callback
        MaxSdkCallbacks.Interstitial.OnAdLoadedEvent += OnInterstitialLoadedEvent;
        MaxSdkCallbacks.Interstitial.OnAdLoadFailedEvent += OnInterstitialLoadFailedEvent;
        MaxSdkCallbacks.Interstitial.OnAdDisplayedEvent += OnInterstitialDisplayedEvent;
        MaxSdkCallbacks.Interstitial.OnAdClickedEvent += OnInterstitialClickedEvent;
        MaxSdkCallbacks.Interstitial.OnAdHiddenEvent += OnInterstitialHiddenEvent;
        MaxSdkCallbacks.Interstitial.OnAdDisplayFailedEvent += OnInterstitialAdFailedToDisplayEvent;
        MaxSdkCallbacks.Interstitial.OnAdRevenuePaidEvent += OnInterstitialAdRevenuePaidEvent;

        // Load the first interstitial
        LoadInterstitial();
    }

    private void OnDestroy()
    {
        MaxSdkCallbacks.Interstitial.OnAdLoadedEvent -= OnInterstitialLoadedEvent;
        MaxSdkCallbacks.Interstitial.OnAdLoadFailedEvent -= OnInterstitialLoadFailedEvent;
        MaxSdkCallbacks.Interstitial.OnAdDisplayedEvent -= OnInterstitialDisplayedEvent;
        MaxSdkCallbacks.Interstitial.OnAdClickedEvent -= OnInterstitialClickedEvent;
        MaxSdkCallbacks.Interstitial.OnAdHiddenEvent -= OnInterstitialHiddenEvent;
        MaxSdkCallbacks.Interstitial.OnAdDisplayFailedEvent -= OnInterstitialAdFailedToDisplayEvent;
        MaxSdkCallbacks.Interstitial.OnAdRevenuePaidEvent -= OnInterstitialAdRevenuePaidEvent;
    }

    public void LoadInterstitial()
    {
        if (IsAdUnitIdEmptyOrNull()) return;

        MaxSdk.LoadInterstitial(adUnitId);
    }

    public void ShowInterstitial(Action onDisplayed, Action onClicked, Action onHidden, Action onAdFailedToDisplay, Action<MaxSdkBase.AdInfo> onAdRevenuePaid)
    {
        if (IsAdUnitIdEmptyOrNull()) return;

        if (MaxSdk.IsInterstitialReady(adUnitId))
        {
            onDisplayedEventHandle = onDisplayed;
            onClickedEventHandle = onClicked;
            onHiddenEventHandle = onHidden;
            onAdFailedToDisplayEventHandle = onAdFailedToDisplay;
            onAdRevenuePaidEventHandle = onAdRevenuePaid;
            MaxSdk.ShowInterstitial(adUnitId);
        }
        else
        {
            LoadInterstitial();
            onAdFailedToDisplay?.Invoke();
        }
    }

    public bool IsInterstitialReady()
    {
        if (IsAdUnitIdEmptyOrNull()) return false;

        return MaxSdk.IsInterstitialReady(adUnitId);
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
    private void OnInterstitialLoadedEvent(string adUnitId, MaxSdk.AdInfo adInfo)
    {
        // Interstitial ad is ready for you to show. MaxSdk.IsInterstitialReady(adUnitId) now returns 'true'

        // Reset retry attempt
        retryAttempt = 0;
    }

    private void OnInterstitialLoadFailedEvent(string adUnitId, MaxSdk.ErrorInfo errorInfo)
    {
        // Interstitial ad failed to load
        // AppLovin recommends that you retry with exponentially higher delays, up to a maximum delay (in this case 64 seconds)

        retryAttempt++;
        double retryDelay = Math.Pow(2, Math.Min(6, retryAttempt));

        StartCoroutine(RetryLoad((float)retryDelay));
    }

    IEnumerator RetryLoad(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (this != null)
        {
            LoadInterstitial();
        }
    }

    private void OnInterstitialDisplayedEvent(string adUnitId, MaxSdk.AdInfo adInfo) 
    {
        onDisplayedEventHandle?.Invoke();
        onDisplayedEventHandle = null;
    }

    private void OnInterstitialAdFailedToDisplayEvent(string adUnitId, MaxSdk.ErrorInfo errorInfo, MaxSdk.AdInfo adInfo)
    {
        // Interstitial ad failed to display. AppLovin recommends that you load the next ad.
        LoadInterstitial();
        onAdFailedToDisplayEventHandle?.Invoke();
        onAdFailedToDisplayEventHandle = null;
    }

    private void OnInterstitialClickedEvent(string adUnitId, MaxSdk.AdInfo adInfo) 
    {
        onClickedEventHandle?.Invoke();
        onClickedEventHandle = null;
    }

    private void OnInterstitialHiddenEvent(string adUnitId, MaxSdk.AdInfo adInfo)
    {
        // Interstitial ad is hidden. Pre-load the next ad.
        LoadInterstitial();
        onHiddenEventHandle?.Invoke();
        onHiddenEventHandle = null;
    }

    private void OnInterstitialAdRevenuePaidEvent(string adUnitId, MaxSdk.AdInfo adInfo)
    {
        onAdRevenuePaidEventHandle?.Invoke(adInfo);
        onAdRevenuePaidEventHandle = null;
    }
    #endregion
}
