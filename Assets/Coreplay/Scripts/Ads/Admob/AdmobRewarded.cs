using System;
using System.Collections;
using System.Collections.Generic;
using GoogleMobileAds.Api;
using UnityEngine;
using UnityEngine.UI;

public class AdmobRewarded : MonoBehaviour
{
    [Header("-Leave adUnitId empty if not available")]
#if UNITY_IOS
    [SerializeField] string adUnitId = "";
#else // Android 
    [SerializeField] string adUnitId = "";
#endif

    private RewardedAd rewardedAd;

    private Action onReceivedRewardHandle = null;
    private Action onFailedToDisplayHandle = null;
    private Action onAdHiddenEventHandle = null;
    private Action<AdValue> onAdRevenuePaidEventHandle = null;

    bool adRewardedPending = false;
    bool adHiddenPending;
    bool adFailedPending;
    bool adRevenuePending;
    AdValue pendingRevenue;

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
        if (rewardedAd != null)
        {
            DestroyAd();
        }

        Debug.Log("Loading rewarded ad.");

        // Create our request used to load the ad.
        var adRequest = new AdRequest();

        // Send the request to load the ad.
        RewardedAd.Load(adUnitId, adRequest, (RewardedAd ad, LoadAdError error) =>
        {
            // If the operation failed with a reason.
            if (error != null)
            {
                Debug.Log("Rewarded ad failed to load an ad with error : " + error);
                return;
            }
            // If the operation failed for unknown reasons.
            // This is an unexpected error, please report this bug if it happens.
            if (ad == null)
            {
                Debug.Log("Unexpected error: Rewarded load event fired with null ad and null error.");
                return;
            }

            // The operation completed successfully.
            Debug.Log("Rewarded ad loaded with response : " + ad.GetResponseInfo());
            rewardedAd = ad;

            // Register to ad events to extend functionality.
            RegisterEventHandlers(ad);

        });
    }

    /// <summary>
    /// Shows the ad.
    /// </summary>
    public void ShowAd(Action onReceivedReward, Action onAdHidden, Action onFailedToDisplay, Action<AdValue> onAdRevenuePaid)
    {
        if (IsAdUnitIdEmptyOrNull() == false && rewardedAd != null && rewardedAd.CanShowAd())
        {
            onReceivedRewardHandle = onReceivedReward;
            onAdHiddenEventHandle = onAdHidden;
            onFailedToDisplayHandle = onFailedToDisplay;
            onAdRevenuePaidEventHandle = onAdRevenuePaid;

            Debug.Log("Showing rewarded ad.");
            rewardedAd.Show((Reward reward) =>
            {
                Debug.Log(String.Format("Rewarded ad granted a reward: {0} {1}", reward.Amount, reward.Type));
                adRewardedPending = true;
            });
        }
        else
        {
            onReceivedRewardHandle = null;
            onAdHiddenEventHandle = null;
            onFailedToDisplayHandle = null;
            onAdRevenuePaidEventHandle = null;
            onFailedToDisplay?.Invoke();
            LoadAd();
            Debug.Log("Rewarded ad is not ready yet.");
        }
    }

    public bool CanShowAd()
    {
        if (IsAdUnitIdEmptyOrNull()) return false;

        return rewardedAd != null && rewardedAd.CanShowAd();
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
            // This runs on the Main Thread every frame
            if (adRewardedPending)
            {
                adRewardedPending = false;
                try
                {
                    onReceivedRewardHandle?.Invoke();
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                }
                onReceivedRewardHandle = null;
            }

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
                LoadAd();
            }

            if (adFailedPending)
            {
                adFailedPending = false;
                try
                {
                    onFailedToDisplayHandle?.Invoke();
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                }
                onFailedToDisplayHandle = null;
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
        onReceivedRewardHandle = null;
        onAdHiddenEventHandle = null;
        onFailedToDisplayHandle = null;
        onAdRevenuePaidEventHandle = null;
    }

    /// <summary>
    /// Destroys the ad.
    /// </summary>
    public void DestroyAd()
    {
        if (IsAdUnitIdEmptyOrNull()) return;

        if (rewardedAd != null)
        {
            Debug.Log("Destroying rewarded ad.");
            rewardedAd.Destroy();
            rewardedAd = null;
        }
    }

    private void RegisterEventHandlers(RewardedAd ad)
    {
        ad.OnAdPaid += (AdValue adValue) =>
        {
            Debug.Log(String.Format("Rewarded ad paid {0} {1}.",
                adValue.Value,
                adValue.CurrencyCode));

            pendingRevenue = adValue;
            adRevenuePending = true;
        };

        ad.OnAdImpressionRecorded += () =>
        {
            Debug.Log("Rewarded ad recorded an impression.");
        };

        ad.OnAdClicked += () =>
        {
            Debug.Log("Rewarded ad was clicked.");
        };

        ad.OnAdFullScreenContentOpened += () =>
        {
            Debug.Log("Rewarded ad full screen content opened.");
        };

        ad.OnAdFullScreenContentClosed += () =>
        {
            Debug.Log("Rewarded ad full screen content closed.");
            adHiddenPending = true;
        };

        ad.OnAdFullScreenContentFailed += (AdError error) =>
        {
            Debug.Log("Rewarded ad full screen content Failed.");
            adFailedPending = true;
        };
    }
}



