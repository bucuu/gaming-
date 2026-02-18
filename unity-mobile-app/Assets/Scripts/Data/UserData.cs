using System;
using System.Collections.Generic;
using UnityEngine;

namespace KatkiEkonomisi.Data
{
    [Serializable]
    public enum UserLevel
    {
        Katilimci = 0,
        BaglantiKurucu = 1,
        DestekVeren = 2,
        EtkiSahibi = 3,
        Lider = 4
    }

    [Serializable]
    public class Badge
    {
        public string Id;
        public string Name;
        public string Description;
        public string IconPath;
        public DateTime EarnedAt;
    }

    [Serializable]
    public class ContributionRecord
    {
        public string Id;
        public ContributionType Type;
        public int XpEarned;
        public int CoinsEarned;
        public DateTime Timestamp;
        public string Description;
    }

    [Serializable]
    public class UserData
    {
        public string UserId;
        public string Username;
        public string DisplayName;
        public string AvatarUrl;
        public string Bio;
        public string Profession;

        // Economy
        public int TotalXP;
        public int Coins;
        public UserLevel CurrentLevel;
        public int VisibilityScore;

        // Contribution tracking
        public int PostCount;
        public int MentoringSessionCount;
        public int EventsAttended;
        public int TrainingGiven;
        public int ReferralsGiven;
        public int ReferralsReceived;

        // Career
        public bool HasUploadedCV;
        public bool IsCVBoosted;
        public DateTime CVBoostExpiry;

        // Gamification
        public List<Badge> Badges = new List<Badge>();
        public List<ContributionRecord> ContributionHistory = new List<ContributionRecord>();
        public List<string> Connections = new List<string>();

        // Flags
        public bool IsVIPMember;
        public DateTime LastActiveAt;
        public DateTime CreatedAt;

        public int GetLevelXPThreshold(UserLevel level)
        {
            return level switch
            {
                UserLevel.Katilimci       => 0,
                UserLevel.BaglantiKurucu => 500,
                UserLevel.DestekVeren    => 2000,
                UserLevel.EtkiSahibi     => 6000,
                UserLevel.Lider          => 15000,
                _                        => 0
            };
        }

        public int XPForNextLevel()
        {
            var nextLevel = (UserLevel)Math.Min((int)CurrentLevel + 1, (int)UserLevel.Lider);
            return GetLevelXPThreshold(nextLevel) - TotalXP;
        }

        public float LevelProgress()
        {
            int currentThreshold = GetLevelXPThreshold(CurrentLevel);
            int nextThreshold = GetLevelXPThreshold(
                (UserLevel)Math.Min((int)CurrentLevel + 1, (int)UserLevel.Lider));

            if (nextThreshold == currentThreshold) return 1f;
            return Mathf.Clamp01((float)(TotalXP - currentThreshold) / (nextThreshold - currentThreshold));
        }
    }
}
