using System;
#if UNITY_ANDROID
using Unity.Notifications.Android;
#elif UNITY_IOS
using Unity.Notifications.iOS;
#endif

public static class NotificationUtility
{
    public static void ScheduleNotification(string title, string message, int secondsFromNow)
    {
#if UNITY_ANDROID
        var channel = new AndroidNotificationChannel()
        {
            Id = "monster_channel",
            Name = "Monster Alerts",
            Importance = Importance.Default,
            Description = "Monster Care Reminders"
        };
        AndroidNotificationCenter.RegisterNotificationChannel(channel);

        var notification = new AndroidNotification
        {
            Title = title,
            Text = message,
            FireTime = DateTime.Now.AddSeconds(secondsFromNow)
        };

        AndroidNotificationCenter.SendNotification(notification, "monster_channel");

#elif UNITY_IOS
        var trigger = new iOSNotificationTimeIntervalTrigger
        {
            TimeInterval = new TimeSpan(0, 0, secondsFromNow),
            Repeats = false
        };

        var notification = new iOSNotification
        {
            Identifier = Guid.NewGuid().ToString(),
            Title = title,
            Body = message,
            ShowInForeground = true,
            ForegroundPresentationOption = PresentationOption.Alert | PresentationOption.Sound,
            Trigger = trigger
        };

        iOSNotificationCenter.ScheduleNotification(notification);
#endif
    }

    public static void CancelAllNotifications()
    {
#if UNITY_ANDROID
        AndroidNotificationCenter.CancelAllScheduledNotifications();
#elif UNITY_IOS
        iOSNotificationCenter.RemoveAllScheduledNotifications();
#endif
    }

    public static void ClearAllNotifications()
    {
#if UNITY_ANDROID
        AndroidNotificationCenter.CancelAllDisplayedNotifications();
#elif UNITY_IOS
        IOSNotificationCenter.RemoveAllDeliveredNotifications();
#endif
    }
}
