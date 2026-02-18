using System;
using UnityEngine;
using KatkiEkonomisi.Data;

namespace KatkiEkonomisi.Core
{
    public class LevelSystem
    {
        private UserData _user;

        // Level-up olayı: UI ve diğer sistemler abone olabilir
        public event Action<UserLevel, UserLevel> OnLevelUp;

        // Her level için farklı katkı tipi çeşitliliği zorunluluğu
        private static readonly int[] DiversityRequirements = { 0, 2, 3, 4, 5 };

        public LevelSystem(UserData user)
        {
            _user = user;
        }

        public void AddXP(int amount)
        {
            if (amount <= 0) return;

            _user.TotalXP += amount;
            CheckLevelUp();
        }

        private void CheckLevelUp()
        {
            var nextLevel = (UserLevel)Math.Min((int)_user.CurrentLevel + 1, (int)UserLevel.Lider);

            if (_user.CurrentLevel == UserLevel.Lider) return;

            bool hasEnoughXP = _user.TotalXP >= _user.GetLevelXPThreshold(nextLevel);
            bool hasDiversity = HasRequiredDiversity(nextLevel);

            if (hasEnoughXP && hasDiversity)
            {
                var previousLevel = _user.CurrentLevel;
                _user.CurrentLevel = nextLevel;

                Debug.Log($"[LevelSystem] Level UP! {previousLevel} -> {nextLevel}");
                OnLevelUp?.Invoke(previousLevel, nextLevel);

                // Recursive: birden fazla level atlayabilir
                CheckLevelUp();
            }
        }

        /// <summary>
        /// Level atlamak için XP yanında katkı çeşitliliği de gerekir.
        /// </summary>
        private bool HasRequiredDiversity(UserLevel targetLevel)
        {
            int required = DiversityRequirements[(int)targetLevel];
            int actual   = CountContributionTypes();
            return actual >= required;
        }

        private int CountContributionTypes()
        {
            int count = 0;
            if (_user.PostCount > 0)               count++;
            if (_user.MentoringSessionCount > 0)   count++;
            if (_user.EventsAttended > 0)          count++;
            if (_user.TrainingGiven > 0)           count++;
            if (_user.ReferralsGiven > 0)          count++;
            if (_user.HasUploadedCV)               count++;
            return count;
        }

        public string GetLevelTitle(UserLevel level) => level switch
        {
            UserLevel.Katilimci       => "Katilimci",
            UserLevel.BaglantiKurucu => "Baglanti Kurucu",
            UserLevel.DestekVeren    => "Destek Veren",
            UserLevel.EtkiSahibi     => "Etki Sahibi",
            UserLevel.Lider          => "Lider",
            _                        => "Bilinmiyor"
        };

        public string GetLevelDescription(UserLevel level) => level switch
        {
            UserLevel.Katilimci       => "Topluluga ilk adimini attin. Katkilar yaptikca yukseleceksin.",
            UserLevel.BaglantiKurucu => "Baglantilarin gucleniyor. Insanlarla aglar kuruyorsun.",
            UserLevel.DestekVeren    => "Destek verdikce gucleniyorsun. Topluluk seni taniyor.",
            UserLevel.EtkiSahibi     => "Etkini hissettiriyorsun. Firsatlar seni ariyor.",
            UserLevel.Lider          => "Liderin vizyonu var. Toplulugu sen sekillendiriyorsun.",
            _                        => ""
        };
    }
}
