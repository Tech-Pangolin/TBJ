using System;
using BigJoker.Api;
using Firebase;
using Firebase.Extensions;
using Firebase.Messaging;
using UnityEngine;
#if UNITY_ANDROID
using UnityEngine.Android;
using Unity.Notifications.Android;

#elif UNITY_IOS
using Unity.Notifications.iOS;
using System.Threading.Tasks;

#endif

namespace BigJoker
{
    public class FirebaseManager
    {
        private static FirebaseApp app;
        private static string fireBaseToken;

        public static void StartReceivingEvents()
        {
            FirebaseMessaging.TokenReceived += OnTokenReceived;
            FirebaseMessaging.MessageReceived += OnMessageReceived;
        }

        public static void StopReceivingEvents()
        {
            FirebaseMessaging.TokenReceived -= OnTokenReceived;
            FirebaseMessaging.MessageReceived -= OnMessageReceived;
        }

        public static async void RequestAuthorization()
        {
#if UNITY_ANDROID

            if (!Permission.HasUserAuthorizedPermission("android.permission.POST_NOTIFICATIONS"))
                Permission.RequestUserPermission("android.permission.POST_NOTIFICATIONS");

            var channel = new AndroidNotificationChannel()
            {
                Id = "channel_id",
                Name = "Default Channel",
                Importance = Importance.High,
                Description = "Generic notifications"
            };
            AndroidNotificationCenter.RegisterNotificationChannel(channel);
#elif UNITY_IOS
            // Check if this is working, if not revert to the code from unity doc for Mobile Notifications.
            var authorizationOption = AuthorizationOption.Alert | AuthorizationOption.Badge;
            using var req = new AuthorizationRequest(authorizationOption, true);

            while (!req.IsFinished)
                await Task.Yield();

            string res = "\n RequestAuthorization:";
            res += "\n finished: " + req.IsFinished;
            res += "\n granted :  " + req.Granted;
            res += "\n error:  " + req.Error;
            res += "\n deviceToken:  " + req.DeviceToken;
            Debug.Log(res);
#endif
        }

        public static void Initialize()
        {
            RequestAuthorization();
            FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
            {
                var dependencyStatus = task.Result;
                if (dependencyStatus == DependencyStatus.Available)
                {
                    // Create and hold a reference to your FirebaseApp,
                    // where app is a Firebase.FirebaseApp property of your application class.
                    app = FirebaseApp.DefaultInstance;
                    GetTokenAsync();
                }
                // Set a flag here to indicate whether Firebase is ready to use by your app.
                else
                    Debug.LogError($"Could not resolve all Firebase dependencies: {dependencyStatus}");
                // Firebase Unity SDK is not safe to use here.
            });
        }

        private static async void GetTokenAsync()
        {
            var task = FirebaseMessaging.GetTokenAsync();
            await task;
            if (!task.IsCompleted) return;
            fireBaseToken = task.Result;
            // Debug.Log($"Token : {fireBaseToken}");
            GameApi.UpdateDeviceId(new(fireBaseToken), (success, data) => { Debug.Log("Firebase Token: " + fireBaseToken); });
        }


        public static void OnTokenReceived(object sender, TokenReceivedEventArgs token)
        {
            Debug.Log("Received Registration Token: " + token.Token);
        }

        public static void OnMessageReceived(object sender, MessageReceivedEventArgs e)
        {
            Debug.Log("Received a new message from: " + e.Message);

#if UNITY_ANDROID
            var notification = new AndroidNotification()
            {
                Title = e.Message.Notification.Title,
                Text = e.Message.Notification.Body,
                LargeIcon = "icon_1",
                FireTime = DateTime.Now.AddSeconds(2)
            };

            AndroidNotificationCenter.SendNotification(notification, "channel_id");
#elif UNITY_IOS
            var timeTrigger = new iOSNotificationTimeIntervalTrigger()
            {
                TimeInterval = new TimeSpan(0, 0, 2), Repeats = false
            };

            var notification = new iOSNotification()
            {
                // You can specify a custom identifier which can be used to manage the notification later.
                // If you don't provide one, a unique string will be generated automatically.
                Identifier = "_notification_01",
                Title = e.Message.Notification.Title,
                Body = e.Message.Notification.Body,
                Subtitle = "",
                ShowInForeground = true,
                ForegroundPresentationOption = (PresentationOption.Alert | PresentationOption.Sound),
                CategoryIdentifier = "category_a",
                ThreadIdentifier = "thread1",
                Trigger = timeTrigger,
            };

            iOSNotificationCenter.ScheduleNotification(notification);
#endif
        }
    }
}