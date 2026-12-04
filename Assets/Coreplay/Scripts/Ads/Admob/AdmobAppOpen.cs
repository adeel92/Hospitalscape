using System;
using System.Collections;
using System.Collections.Generic;
using GoogleMobileAds.Api;
using UnityEngine;
using UnityEngine.UI;

public class AdmobAppOpen : MonoBehaviour
{
    [Header("-Leave adUnitId empty if not available")]
#if UNITY_IOS
    [SerializeField] string adUnitId = "";
#else // Android 
    [SerializeField] string adUnitId = "";
#endif

    private readonly TimeSpan TIMEOUT = TimeSpan.FromHours(4);
    private DateTime expireTime;
    private AppOpenAd appOpenAd;

    private Action onAdHiddenEventHandle = null;
    private Action onAdDisplayFailedEvent = null;
    private Action<AdValue> onAdRevenuePaidEventHandle = null;

    bool adHiddenPending = false;
    bool adFailedPending = false;
    bool adRevenuePending = false;
    AdValue pendingRevenue = null;

    private void Awake()
    {
        if (!string.IsNullOrEmpty(adUnitId))
        {
            StartCoroutine(CorotineUpdate());
        }
    }

    /// <summary>
    /// Loads the ad.
    /// </summary>
    public void LoadAd()
    {
        if (IsAdUnitIdEmptyOrNull()) return;

        // Clean up the old ad before loading a new one.
        if (appOpenAd != null)
        {
            DestroyAd();
        }

        Debug.Log("Loading app open ad.");

        // Create our request used to load the ad.
        var adRequest = new AdRequest();

        // Send the request to load the ad.
        AppOpenAd.Load(adUnitId, adRequest, (AppOpenAd ad, LoadAdError error) =>
        {
            // If the operation failed with a reason.
            if (error != null)
            {
                Debug.Log("App open ad failed to load an ad with error : "
                                + error);
                return;
            }

            // If the operation failed for unknown reasons.
            // This is an unexpected error, please report this bug if it happens.
            if (ad == null)
            {
                Debug.Log("Unexpected error: App open ad load event fired with " +
                               " null ad and null error.");
                return;
            }

            // The operation completed successfully.
            Debug.Log("App open ad loaded with response : " + ad.GetResponseInfo());
            appOpenAd = ad;

            // App open ads can be preloaded for up to 4 hours.
            expireTime = DateTime.Now + TIMEOUT;

            // Register to ad events to extend functionality.
            RegisterEventHandlers(ad);
        });
    }

    /// <summary>
    /// Shows the ad.
    /// </summary>
    public void ShowAd(Action onAdHidden, Action onAdDisplayFailed, Action<AdValue> onAdRevenuePaid)
    {
        // App open ads can be preloaded for up to 4 hours.
        if (IsAdUnitIdEmptyOrNull() == false && appOpenAd != null && CanShowAd())
        {
            Debug.Log("Showing app open ad.");
            onAdHiddenEventHandle = onAdHidden;
            onAdDisplayFailedEvent = onAdDisplayFailed;
            onAdRevenuePaidEventHandle = onAdRevenuePaid;
            appOpenAd.Show();
        }
        else
        {
            onAdHiddenEventHandle = null;
            onAdRevenuePaidEventHandle = null;
            onAdDisplayFailedEvent = null;
            onAdDisplayFailed?.Invoke();
            LoadAd();
            Debug.Log("App open ad is not ready yet.");
        }
    }

    public bool CanShowAd()
    {
        if (IsAdUnitIdEmptyOrNull()) return false;

        return appOpenAd != null && appOpenAd.CanShowAd() && DateTime.Now < expireTime;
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

    private IEnumerator CorotineUpdate()
    {
        while (true)
        {
            if (adHiddenPending)
            {
                adHiddenPending = false;
                try
                {
                    onAdHiddenEventHandle?.Invoke();
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                }
                onAdHiddenEventHandle = null;
                LoadAd(); // Safe to load next ad here
            }

            if (adFailedPending)
            {
                adFailedPending = false;
                try
                {
                    onAdDisplayFailedEvent?.Invoke();
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                }
                onAdDisplayFailedEvent = null;
                LoadAd();
            }


            if (adRevenuePending)
            {
                adRevenuePending = false;
                try
                {
                    onAdRevenuePaidEventHandle?.Invoke(pendingRevenue);
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                }
                onAdRevenuePaidEventHandle = null;
            }

            yield return null;
        }
    }

    private void OnDestroy()
    {
        onAdHiddenEventHandle = null;
        onAdRevenuePaidEventHandle = null;
        onAdDisplayFailedEvent = null;
    }

    /// <summary>
    /// Destroys the ad.
    /// </summary>
    public void DestroyAd()
    {
        if (IsAdUnitIdEmptyOrNull()) return;

        if (appOpenAd != null)
        {
            Debug.Log("Destroying app open ad.");
            appOpenAd.Destroy();
            appOpenAd = null;
        }
    }

    private void RegisterEventHandlers(AppOpenAd ad)
    {
        ad.OnAdPaid += (AdValue adValue) =>
        {
            Debug.Log(String.Format("App open ad paid {0} {1}.", adValue.Value, adValue.CurrencyCode));
            adRevenuePending = true;
            pendingRevenue = adValue;
        };

        ad.OnAdImpressionRecorded += () =>
        {
            Debug.Log("App open ad recorded an impression.");
        };

        ad.OnAdClicked += () =>
        {
            Debug.Log("App open ad was clicked.");
        };

        ad.OnAdFullScreenContentOpened += () =>
        {
            Debug.Log("App open ad full screen content opened.");
        };

        ad.OnAdFullScreenContentClosed += () =>
        {
            Debug.Log("App open ad full screen content closed.");
            adHiddenPending = true;
        };

        ad.OnAdFullScreenContentFailed += (AdError error) =>
        {
            Debug.Log("Appopen view full screen content closed.");
            adFailedPending = true;
        };
    }
}
