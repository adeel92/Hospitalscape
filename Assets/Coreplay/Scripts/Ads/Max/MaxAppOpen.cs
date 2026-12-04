using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

public class MaxAppOpen : MonoBehaviour
{
    [Header("-Leave adUnitId empty if not available")]
#if UNITY_IOS
    [SerializeField] string adUnitId = "";
#else // UNITY_ANDROID
    [SerializeField] string adUnitId = "";
#endif

    private Action onAdHiddenEventHandle = null;
    private Action onAdDisplayFailedEvent = null;
    private Action<MaxSdkBase.AdInfo> onAdRevenuePaidEventHandle = null;


    public void InitializeAppOpenAds()
    {
        if (IsAdUnitIdEmptyOrNull()) return;

        MaxSdkCallbacks.AppOpen.OnAdHiddenEvent += OnAdHiddenEvent;
        MaxSdkCallbacks.AppOpen.OnAdDisplayFailedEvent += OnAdDisplayFailedEvent;
        MaxSdkCallbacks.AppOpen.OnAdRevenuePaidEvent += OnAppOpenAdRevenuePaidEvent;

        LoadAppOpen();
    }

    private void OnDestroy()
    {
        MaxSdkCallbacks.AppOpen.OnAdHiddenEvent -= OnAdHiddenEvent;
        MaxSdkCallbacks.AppOpen.OnAdDisplayFailedEvent -= OnAdDisplayFailedEvent;
        MaxSdkCallbacks.AppOpen.OnAdRevenuePaidEvent -= OnAppOpenAdRevenuePaidEvent;
    }

    public void ShowAppOpen(Action onAdHidden, Action onAdDisplayFailed, Action<MaxSdkBase.AdInfo> onAdRevenuePaid)
    {
        if (IsAdUnitIdEmptyOrNull()) return;

        if (MaxSdk.IsAppOpenAdReady(adUnitId))
        {
            onAdHiddenEventHandle = onAdHidden;
            onAdDisplayFailedEvent = onAdDisplayFailed;
            onAdRevenuePaidEventHandle = onAdRevenuePaid;
            MaxSdk.ShowAppOpenAd(adUnitId);
        }
        else
        {
            LoadAppOpen();
            onAdDisplayFailed?.Invoke();
        }
    }

    public void LoadAppOpen()
    {
        if (IsAdUnitIdEmptyOrNull()) return;

        MaxSdk.LoadAppOpenAd(adUnitId);
    }

    public bool IsAppOpenReady()
    {
        if (IsAdUnitIdEmptyOrNull()) return false;

        return MaxSdk.IsAppOpenAdReady(adUnitId);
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
    private void OnAdHiddenEvent(string adUnitId, MaxSdk.AdInfo adInfo)
    {
        onAdHiddenEventHandle?.Invoke();
        onAdHiddenEventHandle = null;
        LoadAppOpen();
    }

    private void OnAdDisplayFailedEvent(string adUnitId, MaxSdk.ErrorInfo errorInfo, MaxSdk.AdInfo adInfo)
    {
        onAdDisplayFailedEvent?.Invoke();
        onAdDisplayFailedEvent = null;
        LoadAppOpen();
    }

    private void OnAppOpenAdRevenuePaidEvent(string adUnitId, MaxSdk.AdInfo adInfo)
    {
        onAdRevenuePaidEventHandle?.Invoke(adInfo);
        onAdRevenuePaidEventHandle = null;
    }
    #endregion;
}
