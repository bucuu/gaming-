using UnityEngine;
using KatkiEkonomisi.Data;

namespace KatkiEkonomisi.Visibility
{
    /// <summary>
    /// Like sayısına değil, kaliteli katkıya dayalı görünürlük skoru hesaplar.
    /// Temel metrik: Destek, Referans, Mentorluk, Katkı Çeşitliliği.
    /// </summary>
    public static class AlgorithmScorer
    {
        // Her katkı tipinin görünürlüğe katkı ağırlığı
        private const float PostWeight       = 1.0f;
        private const float MentoringWeight  = 5.0f;
        private const float ReferralWeight   = 4.0f;
        private const float TrainingWeight   = 6.0f;
        private const float EventWeight      = 2.0f;
        private const float CVWeight         = 3.0f;
        private const float DiversityBonus   = 20.0f;

        public static int CalculateVisibilityScore(UserData user)
        {
            float score = 0f;

            score += user.PostCount              * PostWeight;
            score += user.MentoringSessionCount  * MentoringWeight;
            score += user.ReferralsGiven         * ReferralWeight;
            score += user.TrainingGiven          * TrainingWeight;
            score += user.EventsAttended         * EventWeight;
            score += (user.HasUploadedCV ? 1 : 0) * CVWeight;

            // Çeşitlilik bonusu: birden fazla katkı tipinde aktifse
            int activeTypes = CountActiveTypes(user);
            if (activeTypes >= 3)
                score += DiversityBonus * (activeTypes - 2);

            // Level çarpanı
            float levelMultiplier = 1f + (int)user.CurrentLevel * 0.2f;
            score *= levelMultiplier;

            // CV Boost aktifse +%50 görünürlük
            if (user.IsCVBoosted)
                score *= 1.5f;

            return Mathf.RoundToInt(score);
        }

        private static int CountActiveTypes(UserData user)
        {
            int count = 0;
            if (user.PostCount > 0)             count++;
            if (user.MentoringSessionCount > 0) count++;
            if (user.ReferralsGiven > 0)        count++;
            if (user.TrainingGiven > 0)         count++;
            if (user.EventsAttended > 0)        count++;
            if (user.HasUploadedCV)             count++;
            return count;
        }

        /// <summary>
        /// Profil feed sıralaması için karşılaştırma skoru.
        /// Daha yeni aktivite, skoru artırır.
        /// </summary>
        public static float GetFeedRankScore(UserData user, float recencyHours)
        {
            float baseScore    = CalculateVisibilityScore(user);
            float recencyDecay = Mathf.Exp(-recencyHours / 48f); // 48 saatte yarılanma
            return baseScore * (0.7f + 0.3f * recencyDecay);
        }
    }
}
