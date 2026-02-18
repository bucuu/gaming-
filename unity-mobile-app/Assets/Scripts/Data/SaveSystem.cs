using System;
using System.IO;
using UnityEngine;
using Newtonsoft.Json;
using KatkiEkonomisi.Data;

namespace KatkiEkonomisi.Data
{
    public static class SaveSystem
    {
        private static readonly string SavePath = Path.Combine(Application.persistentDataPath, "user_data.json");
        private static readonly string SettingsPath = Path.Combine(Application.persistentDataPath, "settings.json");

        public static void SaveUser(UserData data)
        {
            try
            {
                string json = JsonConvert.SerializeObject(data, Formatting.Indented);
                File.WriteAllText(SavePath, json);
                Debug.Log("[SaveSystem] User data saved.");
            }
            catch (Exception e)
            {
                Debug.LogError($"[SaveSystem] Save failed: {e.Message}");
            }
        }

        public static UserData LoadUser()
        {
            try
            {
                if (!File.Exists(SavePath))
                    return CreateDefaultUser();

                string json = File.ReadAllText(SavePath);
                return JsonConvert.DeserializeObject<UserData>(json) ?? CreateDefaultUser();
            }
            catch (Exception e)
            {
                Debug.LogError($"[SaveSystem] Load failed: {e.Message}");
                return CreateDefaultUser();
            }
        }

        private static UserData CreateDefaultUser()
        {
            return new UserData
            {
                UserId      = Guid.NewGuid().ToString(),
                Username    = "yeni_kullanici",
                DisplayName = "Yeni Kullanici",
                TotalXP     = 0,
                Coins       = 100, // Welcome bonus
                CurrentLevel = UserLevel.Katilimci,
                VisibilityScore = 0,
                HasUploadedCV = false,
                IsVIPMember = false,
                LastActiveAt = DateTime.UtcNow,
                CreatedAt    = DateTime.UtcNow
            };
        }
    }
}
