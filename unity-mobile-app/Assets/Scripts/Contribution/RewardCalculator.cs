using UnityEngine;
using KatkiEkonomisi.Data;

namespace KatkiEkonomisi.Contribution
{
    /// <summary>
    /// Katkı türü, kullanıcı seviyesi ve günlük streak'e göre dinamik ödül hesaplar.
    /// </summary>
    public static class RewardCalculator
    {
        // Yüksek level kullanıcılar daha fazla XP/Coin alır
        private static readonly float[] LevelMultipliers = { 1.0f, 1.1f, 1.25f, 1.5f, 2.0f };

        // Günlük streak bonusu: 7 gün art arda katılım
        private static float StreakMultiplier(int streakDays)
        {
            if (streakDays >= 30) return 1.5f;
            if (streakDays >= 14) return 1.3f;
            if (streakDays >= 7)  return 1.15f;
            return 1.0f;
        }

        public static (int xp, int coins) Calculate(
            ContributionType type,
            UserData user,
            int streakDays = 0,
            float qualityScore = 1.0f)
        {
            var baseReward = ContributionReward.GetReward(type);

            float levelMult  = LevelMultipliers[(int)user.CurrentLevel];
            float streakMult = StreakMultiplier(streakDays);

            // qualityScore: 0.5 (düşük kalite) - 2.0 (viral/yüksek etki)
            float quality = Mathf.Clamp(qualityScore, 0.5f, 2.0f);

            int finalXP    = Mathf.RoundToInt(baseReward.BaseXP    * levelMult * streakMult * quality);
            int finalCoins = Mathf.RoundToInt(baseReward.BaseCoins * levelMult * streakMult * quality);

            Debug.Log($"[RewardCalculator] {type}: {finalXP} XP, {finalCoins} Coin " +
                      $"(Level x{levelMult}, Streak x{streakMult}, Quality x{quality})");

            return (finalXP, finalCoins);
        }
    }
}
