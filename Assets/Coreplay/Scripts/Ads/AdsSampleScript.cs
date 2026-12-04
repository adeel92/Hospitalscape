using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AdsSampleScript : MonoBehaviour
{
    public void Initialize()
    {
        AdManager.Initialize(null);
    }

    public void ShowInterstitial()
    {
        AdManager.ShowInterstitial(
        () => 
        { 
            Debug.Log("----INTERSTITIAL HIDDEN"); 
        },
        () =>
        {
            Debug.Log("----INTERSTITIAL FAILED");
        });
    }

    public void ShowRewardedVideo()
    {
        AdManager.ShowRewardedVideo(
        () => 
        { 
            Debug.Log("----REWARDED AD REWARD GIVEN"); 
        },
        () => 
        {
            Debug.Log("----REWARDED AD HIDDEN");
        },
        () =>
        {
            Debug.Log("----REWARDED AD FAILED");
        });
    }

    public void ShowTopBanner()
    {
        AdManager.ShowBanner(MaxSdkBase.AdViewPosition.TopCenter);
    }

    public void ShowBottomBanner()
    {
        AdManager.ShowBanner(MaxSdkBase.AdViewPosition.BottomCenter);
    }

    public void HideBanner()
    {
        AdManager.HideBanner();
    }

    public void ShowRectBanner()
    {
        AdManager.ShowRectBanner(MaxSdkBase.AdViewPosition.BottomRight);

    }
    public void HideRectBanner()
    {
        AdManager.HideRectBanner();

    }

    public void ShowAppOpen()
    {
        AdManager.ShowAppOpen(
        () =>
        {
            Debug.Log("----APP OPEN AD HIDDEN");
        },
        () =>
        {
            Debug.Log("----APP OPEN AD FAILED");
        });
    }

    public void ShowMaxDeubWindow()
    {
        AdManager.ShowMaxDebugWindow();
    }
}
