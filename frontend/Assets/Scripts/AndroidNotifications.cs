using System;
#if UNITY_ANDROID
using Unity.Notifications.Android;
using UnityEngine.Android;
#endif
using UnityEngine;

public class AndroidNotifications : MonoBehaviour
{
#if UNITY_ANDROID
    private void OnEnable()
    {
        //CloudMessaging.sendAndroidNotification += SendAndroidAndroidNotification;

    }
    private void OnDisable()
    {
        //CloudMessaging.sendAndroidNotification -= SendAndroidAndroidNotification;
    }
    private void Start()
    {
        RequestAndroidAuthorization();
        RegisterAndroidNotificationChannel();
    }
    public void RequestAndroidAuthorization()
    {
        if (!Permission.HasUserAuthorizedPermission("android.permission.POST_NOTIFICATIONS"))
        {
            Permission.RequestUserPermission("android.permission.POST_NOTIFICATIONS");
        }
    }
    public void RegisterAndroidNotificationChannel()
    {
        var channel = new AndroidNotificationChannel()
        {
            Id = "channel_id",
            Name = "Default Channel",
            Importance = Importance.High,
            Description = "Generic notifications"
        };
        AndroidNotificationCenter.RegisterNotificationChannel(channel);
    }
    public void SendAndroidAndroidNotification(string title, string description, int timeInSeconds)
    {
        var notification = new AndroidNotification()
        {
            Title = title,
            Text = description,
            LargeIcon = "icon_1",
            FireTime = DateTime.Now.AddSeconds(timeInSeconds)
        };

        AndroidNotificationCenter.SendNotification(notification, "channel_id");
    }
#endif
}