using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using System;

public class AdmobBanner : MonoBehaviour
{
    [Header("-Leave adUnitId empty if not available")]
#if UNITY_IOS
    [SerializeField] string adUnitId = "";
#else // Android 
    [SerializeField] string adUnitId = "";
#endif

    private BannerView bannerView;
    private Action onAdHiddenEventHandle = null;
    private Action onAdDisplayFailedEvent = null;
    private Action<AdValue> onAdRevenuePaidEventHandle = null;

    bool adHiddenPending = false;
    bool adFailedPending = false;
    bool adRevenuePending = false;
    AdValue pendingRevenue = null;

    bool isAdLoaded = false;

    private void Awake()
    {
        if (!string.IsNullOrEmpty(adUnitId))
        {
            StartCoroutine(CorotineUpdate());
        }
    }

    /// <summary>
    /// Creates a 320x50 banner at top of the screen.
    /// </summary>
    public void CreateBannerView()
    {
        if (IsAdUnitIdEmptyOrNull()) return;
            
        Debug.Log("Creating banner view.");

        // If we already have a banner, destroy the old one.
        if (bannerView != null)
        {
            DestroyAd();
        }

        // Create a 320x50 banner at top of the screen.
        bannerView = new BannerView(adUnitId, AdSize.Banner, AdPosition.Top);
            
        // Listen to events the banner may raise.
        ListenToAdEvents();

        Debug.Log("Banner view created.");
        bannerView.Hide();
    }

    /// <summary>
    /// Creates the banner view and loads a banner ad.
    /// </summary>
    public void LoadAd()
    {
        if (IsAdUnitIdEmptyOrNull()) return;

        // Create an instance of a banner view first.
        if (bannerView == null)
        {
            CreateBannerView();
        }

        // Create our request used to load the ad.
        var adRequest = new AdRequest();

        // Send the request to load the ad.
        Debug.Log("Loading banner ad.");
        bannerView.LoadAd(adRequest);
    }

    /// <summary>
    /// Shows the ad.
    /// </summary>
    public void ShowAd(AdPosition adPosition, Action onAdHidden, Action onAdDisplayFailed, Action<AdValue> onAdRevenuePaid)
    {
        if (IsAdUnitIdEmptyOrNull() == false && CanShowAd())
        {
            Debug.Log("Showing banner view.");
            onAdHiddenEventHandle = onAdHidden;
            onAdDisplayFailedEvent = onAdDisplayFailed;
            onAdRevenuePaidEventHandle = onAdRevenuePaid;
            bannerView.SetPosition(adPosition);
            bannerView.Show();
        }
        else
        {
            onAdHiddenEventHandle = null;
            onAdRevenuePaidEventHandle = null;
            onAdDisplayFailedEvent = null;
            onAdDisplayFailed?.Invoke();
            LoadAd();
            Debug.Log("Banner ad is not ready yet.");
        }
    }

    /// <summary>
    /// Hides the ad.
    /// </summary>
    public void HideAd()
    {
        if (IsAdUnitIdEmptyOrNull()) return;

        if (bannerView != null)
        {
            Debug.Log("Hiding banner view.");
            bannerView.Hide();
        }
    }

    public bool CanShowAd()
    {
        if (IsAdUnitIdEmptyOrNull()) return false;

        return bannerView != null && isAdLoaded;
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
    /// When you are finished with a BannerView, make sure to call
    /// the Destroy() method before dropping your reference to it.
    /// </summary>
    public void DestroyAd()
    {
        if (IsAdUnitIdEmptyOrNull()) return;

        if (bannerView != null)
        {
            Debug.Log("Destroying banner view.");
            bannerView.Destroy();
            bannerView = null;
        }
    }


    /// <summary>
    /// Listen to events the banner may raise.
    /// </summary>
    private void ListenToAdEvents()
    {
        // Raised when an ad is loaded into the banner view.
        bannerView.OnBannerAdLoaded += () =>
        {
            Debug.Log("Banner view loaded an ad with response : " + bannerView.GetResponseInfo());
            isAdLoaded = true;
        };

        // Raised when an ad fails to load into the banner view.
        bannerView.OnBannerAdLoadFailed += (LoadAdError error) =>
        {
            Debug.LogError("Banner view failed to load an ad with error : " + error);
            isAdLoaded = false;
        };

        // Raised when the ad is estimated to have earned money.
        bannerView.OnAdPaid += (AdValue adValue) =>
        {
            Debug.Log(String.Format("Banner view paid {0} {1}.", adValue.Value, adValue.CurrencyCode));
            adRevenuePending = true;
            pendingRevenue = adValue;
        };

        // Raised when an impression is recorded for an ad.
        bannerView.OnAdImpressionRecorded += () =>
        {
            Debug.Log("Banner view recorded an impression.");
        };

        // Raised when a click is recorded for an ad.
        bannerView.OnAdClicked += () =>
        {
            Debug.Log("Banner view was clicked.");
        };

        // Raised when an ad opened full screen content.
        bannerView.OnAdFullScreenContentOpened += () =>
        {
            Debug.Log("Banner view full screen content opened.");
            adHiddenPending = true;
        };

        // Raised when the ad closed full screen content.
        bannerView.OnAdFullScreenContentClosed += () =>
        {
            Debug.Log("Banner view full screen content closed.");
            adFailedPending = true;
        };
    }
}
