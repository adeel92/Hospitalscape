using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

public class MaxMrec : MonoBehaviour
{
    [Header("-Leave adUnitId empty if not available")]
#if UNITY_IOS
    [SerializeField] string adUnitId = "";
#else // UNITY_ANDROID
    [SerializeField] string adUnitId = "";
#endif

    Action<MaxSdk.AdInfo> onBannerAdRevenuePaidEventHandle;


    public void InitializeMRecAds()
    {
        if (IsAdUnitIdEmptyOrNull()) return;

        // MRECs are sized to 300x250 on phones and tablets
        var adViewConfiguration = new MaxSdk.AdViewConfiguration(MaxSdk.AdViewPosition.Centered);
        MaxSdk.CreateMRec(adUnitId, adViewConfiguration);

        MaxSdkCallbacks.MRec.OnAdLoadedEvent += OnMRecAdLoadedEvent;
        MaxSdkCallbacks.MRec.OnAdLoadFailedEvent += OnMRecAdLoadFailedEvent;
        MaxSdkCallbacks.MRec.OnAdClickedEvent += OnMRecAdClickedEvent;
        MaxSdkCallbacks.MRec.OnAdRevenuePaidEvent += OnMRecAdRevenuePaidEvent;
        MaxSdkCallbacks.MRec.OnAdExpandedEvent += OnMRecAdExpandedEvent;
        MaxSdkCallbacks.MRec.OnAdCollapsedEvent += OnMRecAdCollapsedEvent;
    }

    private void OnDestroy()
    {
        MaxSdkCallbacks.MRec.OnAdLoadedEvent -= OnMRecAdLoadedEvent;
        MaxSdkCallbacks.MRec.OnAdLoadFailedEvent -= OnMRecAdLoadFailedEvent;
        MaxSdkCallbacks.MRec.OnAdClickedEvent -= OnMRecAdClickedEvent;
        MaxSdkCallbacks.MRec.OnAdRevenuePaidEvent -= OnMRecAdRevenuePaidEvent;
        MaxSdkCallbacks.MRec.OnAdExpandedEvent -= OnMRecAdExpandedEvent;
        MaxSdkCallbacks.MRec.OnAdCollapsedEvent -= OnMRecAdCollapsedEvent;
    }

    public void ShowMRec(MaxSdk.AdViewPosition bannerPosition, Action<MaxSdk.AdInfo> onBannerAdRevenuePaid)
    {
        if (IsAdUnitIdEmptyOrNull()) return;

        onBannerAdRevenuePaidEventHandle = onBannerAdRevenuePaid;
        MaxSdk.UpdateMRecPosition(adUnitId, bannerPosition);
        MaxSdk.ShowMRec(adUnitId);
    }

    public void HideBanner()
    {
        if (IsAdUnitIdEmptyOrNull()) return;

        MaxSdk.HideMRec(adUnitId);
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
    public void OnMRecAdLoadedEvent(string adUnitId, MaxSdk.AdInfo adInfo) { }

    public void OnMRecAdLoadFailedEvent(string adUnitId, MaxSdk.ErrorInfo error) { }

    public void OnMRecAdClickedEvent(string adUnitId, MaxSdk.AdInfo adInfo) { }

    public void OnMRecAdRevenuePaidEvent(string adUnitId, MaxSdk.AdInfo adInfo)
    {
        onBannerAdRevenuePaidEventHandle?.Invoke(adInfo);
        onBannerAdRevenuePaidEventHandle = null;
    }

    public void OnMRecAdExpandedEvent(string adUnitId, MaxSdk.AdInfo adInfo) { }

    public void OnMRecAdCollapsedEvent(string adUnitId, MaxSdk.AdInfo adInfo) { }
    #endregion
}
