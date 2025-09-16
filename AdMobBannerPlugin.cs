using GoogleMobileAds.Api;
using RCS.PluginMediation;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;

public class AdMobBannerPlugin : IBannerPlugin
{
    private BannerView _leftBannerView;
    private BannerView _rightBannerView;

    public int bannerImpressionCount = 0;

    private string leftBannerAdMobId;
    private string rightBannerAdMobId;
    private string[] AndroidTestDevices = { "63c9001e-9940-49f6-86a6-10ca1ad1abe1", "72520534-fcad-44b4-8467-17ff2e48ba4c", "a37eece2-bb72-434e-83fc-f3ed50921f50" };
    private string[] iOSTestDevices = { "9661A829-819A-4BD5-BF94-A852AAA3ED66" };

    private List<string> admobTestDevices;

    public void Initialize(string _leftBannerAdMobId, AdPosition leftPosition, string _rightBannerAdMobId, AdPosition rightPosition)
    {
#if UNITY_IOS
        admobTestDevices = new List<string>(iOSTestDevices);
#elif UNITY_ANDROID
        admobTestDevices = new List<string>(AndroidTestDevices);
#endif

        leftBannerAdMobId = _leftBannerAdMobId;
        rightBannerAdMobId = _rightBannerAdMobId;

        RequestConfiguration requestConfig = new RequestConfiguration()
        {
            TestDeviceIds = admobTestDevices
        };
        MobileAds.SetRequestConfiguration(requestConfig);

        MobileAds.Initialize(initStatus =>
        {
            Debug.Log("AdMob SDK Initialized");
            RequestBannerAd(_leftBannerView, leftBannerAdMobId, leftPosition);
            RequestBannerAd(_rightBannerView, rightBannerAdMobId, rightPosition);
        });
    }

    private void RequestBannerAd(BannerView _bannerView, string _bannerAdMobId, AdPosition position)
    {
        // Clean up banner ad before creating a new one.
        if (_bannerView != null)
        {
            _bannerView.Destroy();
        }

        AdSize customSize = new AdSize(AdSize.FullWidth, 32); // Width in dp, Height in dp
        _leftBannerView = new BannerView(leftBannerAdMobId, customSize, AdPosition.Top);

        _bannerView = new BannerView(_bannerAdMobId, AdSize.Banner, position);

        // Register for ad events.
        ListenToAdEvents(_bannerView);

        // Register for ad events.
        AdRequest adRequest = new AdRequest();

        // Load a banner ad.
        _bannerView.LoadAd(adRequest);
    }  

    public void ShowBannerAd()
    {
        if (_leftBannerView != null)
        {
            Debug.Log("Showing banner view.");
            _leftBannerView.Show();
        }
    }

    public void HideBannerAd()
    {
        if (_leftBannerView != null)
        {
            Debug.Log("Hiding banner view.");
            _leftBannerView.Hide();
        }
    }

    public void DestroyBannerAd()
    {
        if (_leftBannerView != null)
        {
            Debug.Log("Destroying banner view.");
            _leftBannerView.Destroy();
            _leftBannerView = null;
        }
    }

    private void ListenToAdEvents(BannerView side)
    {
        side.OnBannerAdLoaded += () =>
        {
            Debug.Log("Banner view loaded an ad with response: " + side.GetResponseInfo());
        };

        side.OnBannerAdLoadFailed += (LoadAdError error) =>
        {
            Debug.LogError("Banner view failed to load an ad with error: " + error);
        };

        side.OnAdImpressionRecorded += () =>
        {
            //custom properties tracking
            Dictionary<string, object> RevenueProperties = new Dictionary<string, object>();
            RevenueProperties.Add("ad_platform", "Google Ad Mob");
            RevenueProperties.Add("ad_type", "Banner");
            RevenueProperties.Add("ad_impression_recorded", "impression");
#if RCS_SOLAR_ENGINE
            SolarEngine.Analytics.track("Google Ad Mob", RevenueProperties);
#endif
        };

        side.OnAdClicked += () =>
        {
            Debug.Log("Banner view was clicked.");
        };

        side.OnAdFullScreenContentOpened += () =>
        {
            Debug.Log("Banner view full screen content opened.");
        };

        side.OnAdFullScreenContentClosed += () =>
        {
            Debug.Log("Banner view full screen content closed.");
        };

        side.OnAdPaid += (AdValue value) =>
        {
            //custom properties tracking

            Dictionary<string, object> RevenueProperties = new Dictionary<string, object>();
            RevenueProperties.Add("ad_platform", "Google");
            RevenueProperties.Add("ad_type", "Banner");
            RevenueProperties.Add("_revenue_amount", value.Value);      // Revenue generated
            RevenueProperties.Add("_currency_type", value.CurrencyCode);
#if RCS_SOLAR_ENGINE
            SolarEngine.Analytics.track("Google Ad Mob", RevenueProperties);
#endif
            TrackAdMobBannerRevenue(value, side.GetAdUnitID());
        };
    }

    private void TrackAdMobBannerRevenue(AdValue adValue, string adUnitId)
    {
#if FIREBASE_INSTALLED
            double revenue = adValue.Value / 1_000_000.0; // Convert micros to USD

            var impressionParameters = new[]
            {
            new Firebase.Analytics.Parameter("ad_platform", "AdMob"),
            new Firebase.Analytics.Parameter("ad_source", "admob"), // Replace with mediation network if known
            new Firebase.Analytics.Parameter("ad_unit_name", adUnitId),
            new Firebase.Analytics.Parameter("ad_format", "banner"),
            new Firebase.Analytics.Parameter("value", revenue),
            new Firebase.Analytics.Parameter("currency", adValue.CurrencyCode ?? "USD")
        };

            Firebase.Analytics.FirebaseAnalytics.LogEvent("ad_impression", impressionParameters);

            Debug.Log($"? AdMob banner revenue logged: ${revenue} from {adUnitId}");
            bannerImpressionCount++;
            Debug.Log($"[Count] Banner Impression #{bannerImpressionCount}");
#endif
    }
}
