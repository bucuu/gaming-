using System;
using UnityEngine;

#if UNITY_ANDROID || UNITY_IOS
using Unity.Notifications.Android;
using Unity.Notifications.iOS;
#endif

namespace KatkiEkonomisi.Core
{
    /// <summary>
    /// Mobil push bildirimleri: fırsat, yeni bağlantı, level-up, streak hatırlatma.
    /// Unity Mobile Notifications paketini kullanır.
    /// </summary>
    public class NotificationService : MonoBehaviour
    {
        public static NotificationService Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            RegisterChannels();
            RequestPermission();
        }

        private void RegisterChannels()
        {
#if UNITY_ANDROID
            var channel = new AndroidNotificationChannel
            {
                Id          = "katki_channel",
                Name        = "Katki Ekonomisi",
                Description = "Firsatlar, level-up ve topluluk bildirimleri",
                Importance  = Importance.High
            };
            AndroidNotificationCenter.RegisterNotificationChannel(channel);
#endif
        }

        private void RequestPermission()
        {
#if UNITY_IOS
            StartCoroutine(RequestIOSPermission());
#endif
        }

#if UNITY_IOS
        private System.Collections.IEnumerator RequestIOSPermission()
        {
            using var req = new AuthorizationRequest(AuthorizationOption.Alert | AuthorizationOption.Badge, true);
            while (!req.IsFinished) yield return null;
            Debug.Log($"[NotificationService] iOS izin: {req.Granted}");
        }
#endif

        public void ScheduleStreakReminder()
        {
#if UNITY_ANDROID
            var notification = new AndroidNotification
            {
                Title        = "Streaginizi koruyun!",
                Text         = "Bugun bir katki yapmayi unutmayin.",
                FireTime     = DateTime.Now.AddHours(20),
                SmallIcon    = "icon_small",
                LargeIcon    = "icon_large",
                RepeatInterval = TimeSpan.FromDays(1)
            };
            AndroidNotificationCenter.SendNotification(notification, "katki_channel");
#endif
        }

        public void SendLevelUpNotification(string levelTitle)
        {
#if UNITY_ANDROID
            var notification = new AndroidNotification
            {
                Title    = "Level Atladiniz!",
                Text     = $"Tebrikler! Artik {levelTitle} seviyesindesiniz.",
                FireTime = DateTime.Now.AddSeconds(1),
                SmallIcon = "icon_small"
            };
            AndroidNotificationCenter.SendNotification(notification, "katki_channel");
#endif
        }

        public void SendOpportunityNotification(string title, string body)
        {
#if UNITY_ANDROID
            var notification = new AndroidNotification
            {
                Title    = title,
                Text     = body,
                FireTime = DateTime.Now.AddSeconds(2),
                SmallIcon = "icon_small"
            };
            AndroidNotificationCenter.SendNotification(notification, "katki_channel");
#endif
        }
    }
}
