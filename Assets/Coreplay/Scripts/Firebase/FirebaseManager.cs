using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using UnityEngine;
using Firebase;
using Firebase.Analytics;
using Firebase.Crashlytics;
using Firebase.Extensions;
using Firebase.Messaging;

public class FirebaseManager : MonoBehaviour
{
    private static FirebaseManager instance;

    [SerializeField] bool initializeAutomatically = true;
    [SerializeField] bool enableFirebase = true;
    [SerializeField] bool enableAnalytics = true;
    [SerializeField] bool enableMessaging = true;
    [SerializeField] bool enableCrashlytics = true;
    [SerializeField] bool enableDebugLog = true;

    [Header("-Should Not be more than 40 characters if it is larger..they will be trimed")]

    DependencyStatus dependencyStatus = DependencyStatus.UnavailableOther;
    private bool firebaseInitialized = false;
    private bool isFirebaseInIntialization = false;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            instance.firebaseInitialized = false;
            instance.isFirebaseInIntialization = false;
            DontDestroyOnLoad(this.gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        FirebaseMessaging.TokenReceived -= OnTokenReceived;
        FirebaseMessaging.MessageReceived -= OnMessageReceived;
    }

    private void Start()
    {
        if (initializeAutomatically)
        {
            Initialize(null);
        }
    }

    public static bool IsSetInitializeAutomatically()
    {
        if (instance == null)
        {
            PrintNullInstanceError();
            return false;
        }

        return instance.initializeAutomatically;
    }

    /// <param name="onSdkInitialized">Is Successful or not</param>
    public static void Initialize(Action<bool> onSdkInitialized)
    {
        if (instance == null)
        {
            PrintNullInstanceError();
            return;
        }

        if (!instance.enableFirebase) return;

        if (instance.isFirebaseInIntialization) return;

        instance.isFirebaseInIntialization = true;
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
        {
            instance.dependencyStatus = task.Result;
            if (instance.dependencyStatus == DependencyStatus.Available)
            {
                instance.InitializedFirebase();
                onSdkInitialized?.Invoke(true);
            }
            else
            {
                Debug.LogError("Could not resolve all Firebase dependencies: " + instance.dependencyStatus);
                onSdkInitialized?.Invoke(false);
            }
            instance.isFirebaseInIntialization = false;
        });
    }

    private void InitializedFirebase()
    {
        DebugLog("Set Analytics to " + enableAnalytics);
        FirebaseAnalytics.SetAnalyticsCollectionEnabled(enableAnalytics);


        if (enableMessaging)
        {
            DebugLog("Initializing Firebase Cloud Messaging (FCM).");
            // Attach event handlers for token and message reception
            FirebaseMessaging.TokenReceived += OnTokenReceived;
            FirebaseMessaging.MessageReceived += OnMessageReceived;
        }

        DebugLog("Set Crashlytics to " + enableCrashlytics);
        Crashlytics.IsCrashlyticsCollectionEnabled = enableCrashlytics;

        firebaseInitialized = true;
        AnalyticsLogin();
    }

    private void DebugLog(string log)
    {
        if (enableDebugLog)
        {
            Debug.Log(log);
        }
    }

    private void AnalyticsLogin()
    {
        // Log an event with no parameters.
        DebugLog("Logging a login event.");
        FirebaseAnalytics.LogEvent(FirebaseAnalytics.EventLogin);
    }

    public static void LogEvent(string log)
    {
        if (instance == null)
        {
            PrintNullInstanceError();
            return;
        }

        if (!instance.enableFirebase) return;
        if (!instance.firebaseInitialized) return;
        if (!instance.enableAnalytics) return;

        string info = log;
        if (info.Length > 40)
        {
            info = info.Substring(0, 40);
        }
        instance.DebugLog(info);
        FirebaseAnalytics.LogEvent(info);
    }


    public static void LogRevenueEventForMax(double revenue, string networkName, string adUnitIdentifier, string adFormat)
    {
        if (instance == null)
        {
            PrintNullInstanceError();
            return;
        }

        if (!instance.enableFirebase) return;
        if (!instance.firebaseInitialized) return;
        if (!instance.enableAnalytics) return;

        Parameter[] impressionParameters = new[]
        {
            new Parameter("ad_platform", "AppLovin"),
            new Parameter("ad_source", networkName),
            new Parameter("ad_unit_name", adUnitIdentifier),
            new Parameter("ad_format", adFormat),
            new Parameter("value", revenue),
            new Parameter("currency", "USD"),
        };

        FirebaseAnalytics.LogEvent("ad_impression_max", impressionParameters);
        instance.DebugLog($"MAX SDK On Ad Revenue : {revenue}, {adUnitIdentifier}");
    }

    private void OnTokenReceived(object sender, TokenReceivedEventArgs token)
    {
        Debug.Log("Received Registration Token: " + token.Token);
    }

    private void OnMessageReceived(object sender, MessageReceivedEventArgs e)
    {
        Debug.Log("Received a new message from: " + e.Message.From);
    }

    private static void PrintNullInstanceError()
    {
        Debug.LogWarning("Instance of " + nameof(FirebaseManager) + " is null");
    }
}

