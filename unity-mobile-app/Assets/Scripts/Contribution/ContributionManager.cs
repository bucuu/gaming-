using System;
using UnityEngine;
using KatkiEkonomisi.Data;
using KatkiEkonomisi.Core;

namespace KatkiEkonomisi.Contribution
{
    /// <summary>
    /// Ana döngüyü yönetir:
    /// Eylem → Ödül hesapla → XP/Coin ver → Badge kontrol → Görünürlük güncelle
    /// </summary>
    public class ContributionManager
    {
        private UserData     _user;
        private LevelSystem  _levelSystem;
        private EconomySystem _economySystem;

        private int _currentStreakDays = 0;

        // Event: UI animasyonları ve bildirimler için
        public event Action<ContributionType, int, int> OnContributionCompleted; // (type, xp, coins)
        public event Action<Badge> OnBadgeEarned;

        public ContributionManager(UserData user, LevelSystem levelSystem, EconomySystem economySystem)
        {
            _user          = user;
            _levelSystem   = levelSystem;
            _economySystem = economySystem;
        }

        /// <summary>
        /// Kullanıcı bir katkı yaptığında çağrılır.
        /// </summary>
        public void RecordContribution(ContributionType type, float qualityScore = 1.0f, string description = "")
        {
            var (xp, coins) = RewardCalculator.Calculate(type, _user, _currentStreakDays, qualityScore);

            // Ödülleri ver
            _levelSystem.AddXP(xp);
            _economySystem.AddCoins(coins);

            // İstatistikleri güncelle
            UpdateCounters(type);

            // Geçmişe kaydet
            _user.ContributionHistory.Add(new ContributionRecord
            {
                Id          = Guid.NewGuid().ToString(),
                Type        = type,
                XpEarned    = xp,
                CoinsEarned = coins,
                Timestamp   = DateTime.UtcNow,
                Description = description
            });

            // Badge kontrolü
            CheckAndAwardBadges(type);

            OnContributionCompleted?.Invoke(type, xp, coins);

            Debug.Log($"[ContributionManager] {type} kaydedildi: +{xp} XP, +{coins} Coin");
        }

        private void UpdateCounters(ContributionType type)
        {
            switch (type)
            {
                case ContributionType.Post:            _user.PostCount++;             break;
                case ContributionType.Mentoring:       _user.MentoringSessionCount++; break;
                case ContributionType.EventAttendance: _user.EventsAttended++;        break;
                case ContributionType.TrainingGiven:   _user.TrainingGiven++;         break;
                case ContributionType.CVUpload:        _user.HasUploadedCV = true;    break;
                case ContributionType.Referral:        _user.ReferralsGiven++;        break;
                case ContributionType.NetworkConnect:
                    // Connection ID ekleme ağ katmanından gelir
                    break;
            }
        }

        private void CheckAndAwardBadges(ContributionType triggerType)
        {
            // İlk post rozeti
            TryAwardBadge("first_post", "Ilk Adim",
                "Ilk iericigini paylastin!", "badges/first_post",
                triggerType == ContributionType.Post && _user.PostCount == 1);

            // Mentor rozeti
            TryAwardBadge("mentor_5", "Mentor",
                "5 kez mentorluk yaptin!", "badges/mentor",
                _user.MentoringSessionCount >= 5);

            // Topluluk öncüsü
            TryAwardBadge("community_pioneer", "Topluluk Oncusu",
                "Her turden katki yaptin!", "badges/pioneer",
                _user.PostCount > 0 && _user.MentoringSessionCount > 0 &&
                _user.EventsAttended > 0 && _user.HasUploadedCV);

            // Egitmen rozeti
            TryAwardBadge("trainer", "Egitmen",
                "Topluluğa egitim verdin!", "badges/trainer",
                _user.TrainingGiven >= 1);
        }

        private void TryAwardBadge(string id, string name, string desc, string iconPath, bool condition)
        {
            if (!condition) return;
            if (_user.Badges.Exists(b => b.Id == id)) return;

            var badge = new Badge
            {
                Id          = id,
                Name        = name,
                Description = desc,
                IconPath    = iconPath,
                EarnedAt    = DateTime.UtcNow
            };

            _user.Badges.Add(badge);
            OnBadgeEarned?.Invoke(badge);
            Debug.Log($"[ContributionManager] Rozet kazanildi: {name}");
        }

        public void SetStreakDays(int days) => _currentStreakDays = days;
    }
}
