using System;
using System.Collections;
using System.Collections.Generic;
using GoogleMobileAds.Api;
using UnityEngine;
using UnityEngine.UI;

public class AdmobInterstitial : MonoBehaviour
{
    [Header("-Leave adUnitId empty if not available")]
#if UNITY_IOS
    [SerializeField] string adUnitId = "";
#else // Android 
    [SerializeField] string adUnitId = "";
#endif

    private InterstitialAd interstitialAd;

    private Action onDisplayedEventHandle = null;
    private Action onClickedEventHandle = null;
    private Action onHiddenEventHandle = null;
    private Action onAdFailedToDisplayEventHandle = null;
    private Action<AdValue> onAdRevenuePaidEventHandle = null;

    bool adHiddenPending = false;
    bool adClickedPending = false;
    bool adFailedPending = false;
    bool adDisplayedPending = false;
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
        if (interstitialAd != null)
        {
            DestroyAd();
        }

        Debug.Log("Loading interstitial ad.");

        // Create our request used to load the ad.
        var adRequest = new AdRequest();

        // Send the request to load the ad.
        InterstitialAd.Load(adUnitId, adRequest, (InterstitialAd ad, LoadAdError error) =>
        {
            // If the operation failed with a reason.
            if (error != null)
            {
                Debug.Log("Interstitial ad failed to load an ad with error : " + error);
                return;
            }
            // If the operation failed for unknown reasons.
            // This is an unexpected error, please report this bug if it happens.
            if (ad == null)
            {
                Debug.Log("Unexpected error: Interstitial load event fired with null ad and null error.");
                return;
            }

            // The operation completed successfully.
            Debug.Log("Interstitial ad loaded with response : " + ad.GetResponseInfo());
            interstitialAd = ad;

            // Register to ad events to extend functionality.
            RegisterEventHandlers(ad);

        });
    }

    /// <summary>
    /// Shows the ad.
    /// </summary>
    public void ShowAd(Action onDisplayed, Action onClicked, Action onHidden, Action onAdFailedToDisplay, Action<AdValue> onAdRevenuePaid)
    {
        if (IsAdUnitIdEmptyOrNull() == false && interstitialAd != null && interstitialAd.CanShowAd())
        {
            onDisplayedEventHandle = onDisplayed;
            onClickedEventHandle = onClicked;
            onHiddenEventHandle = onHidden;
            onAdFailedToDisplayEventHandle = onAdFailedToDisplay;
            onAdRevenuePaidEventHandle = onAdRevenuePaid;
            Debug.Log("Showing interstitial ad.");
            interstitialAd.Show();
        }
        else
        {
            onDisplayedEventHandle = null;
            onClickedEventHandle = null;
            onHiddenEventHandle = null;
            onAdFailedToDisplayEventHandle = null;
            onAdRevenuePaidEventHandle = null;
            onAdFailedToDisplay?.Invoke();
            LoadAd();
            Debug.Log("Interstitial ad is not ready yet.");
        }

    }

    public bool CanShowAd()
    {
        if (IsAdUnitIdEmptyOrNull()) return false;

        return interstitialAd != null && interstitialAd.CanShowAd();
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
            if (adDisplayedPending)
            {
                adDisplayedPending = false;
                try
                {
                    onDisplayedEventHandle?.Invoke();
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                }
                onDisplayedEventHandle = null;
            }

            if (adHiddenPending)
            {
                adHiddenPending = false;
                try
                {
                    onHiddenEventHandle?.Invoke();
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                }
                onHiddenEventHandle = null;
                LoadAd(); // Safe to load next ad here
            }

            if (adFailedPending)
            {
                adFailedPending = false;
                try
                {
                    onAdFailedToDisplayEventHandle?.Invoke();
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                }
                onAdFailedToDisplayEventHandle = null;
                LoadAd();
            }

            if (adClickedPending)
            {
                adClickedPending = false;
                try
                {
                    onClickedEventHandle?.Invoke();
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                }
                onClickedEventHandle = null;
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
        onDisplayedEventHandle = null;
        onClickedEventHandle = null;
        onHiddenEventHandle = null;
        onAdFailedToDisplayEventHandle = null;
        onAdRevenuePaidEventHandle = null;
    }

    /// <summary>
    /// Destroys the ad.
    /// </summary>
    public void DestroyAd()
    {
        if (IsAdUnitIdEmptyOrNull()) return;

        if (interstitialAd != null)
        {
            Debug.Log("Destroying interstitial ad.");
            interstitialAd.Destroy();
            interstitialAd = null;
        }
    }

    private void RegisterEventHandlers(InterstitialAd ad)
    {
        ad.OnAdPaid += (AdValue adValue) =>
        {
            Debug.Log(String.Format("Interstitial ad paid {0} {1}.", adValue.Value, adValue.CurrencyCode));
            adRevenuePending = true;
            this.pendingRevenue = adValue;
        };

        ad.OnAdImpressionRecorded += () =>
        {
            Debug.Log("Interstitial ad recorded an impression.");
        };

        ad.OnAdClicked += () =>
        {
            Debug.Log("Interstitial ad was clicked.");
            adClickedPending = true;
        };

        ad.OnAdFullScreenContentOpened += () =>
        {
            Debug.Log("Interstitial ad full screen content opened.");
            adDisplayedPending = true;
        };

        ad.OnAdFullScreenContentClosed += () =>
        {
            Debug.Log("Interstitial ad full screen content closed.");
            adHiddenPending = true;
        };

        ad.OnAdFullScreenContentFailed += (AdError error) =>
        {
            adFailedPending = true;
            Debug.Log("Interstitial ad full screen content Failed.");

        };
    }
}