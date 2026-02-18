using System;

namespace KatkiEkonomisi.Contribution
{
    public enum ContributionType
    {
        Post            = 0,  // İçerik paylaşımı
        Mentoring       = 1,  // Mentorluk seansı
        EventAttendance = 2,  // Etkinliğe katılım
        TrainingGiven   = 3,  // Eğitim verme
        CVUpload        = 4,  // CV yükleme
        Referral        = 5,  // Referans verme
        NetworkConnect  = 6,  // Bağlantı kurma
        CommentSupport  = 7,  // Yorum/destek yazma
        ProjectShare    = 8,  // Proje paylaşımı
        JobPosting      = 9   // İş ilanı paylaşımı
    }

    [Serializable]
    public class ContributionReward
    {
        public ContributionType Type;
        public int BaseXP;
        public int BaseCoins;
        public string Description;

        public static ContributionReward GetReward(ContributionType type) => type switch
        {
            ContributionType.Post            => new ContributionReward { Type = type, BaseXP = 20,  BaseCoins = 10,  Description = "Icerik paylasimi" },
            ContributionType.Mentoring       => new ContributionReward { Type = type, BaseXP = 80,  BaseCoins = 40,  Description = "Mentorluk seansi" },
            ContributionType.EventAttendance => new ContributionReward { Type = type, BaseXP = 30,  BaseCoins = 15,  Description = "Etkinlige katilim" },
            ContributionType.TrainingGiven   => new ContributionReward { Type = type, BaseXP = 100, BaseCoins = 60,  Description = "Egitim verme" },
            ContributionType.CVUpload        => new ContributionReward { Type = type, BaseXP = 50,  BaseCoins = 25,  Description = "CV yukleme" },
            ContributionType.Referral        => new ContributionReward { Type = type, BaseXP = 60,  BaseCoins = 30,  Description = "Referans verme" },
            ContributionType.NetworkConnect  => new ContributionReward { Type = type, BaseXP = 10,  BaseCoins = 5,   Description = "Baglanti kurma" },
            ContributionType.CommentSupport  => new ContributionReward { Type = type, BaseXP = 5,   BaseCoins = 2,   Description = "Destek yorumu" },
            ContributionType.ProjectShare    => new ContributionReward { Type = type, BaseXP = 40,  BaseCoins = 20,  Description = "Proje paylasimi" },
            ContributionType.JobPosting      => new ContributionReward { Type = type, BaseXP = 35,  BaseCoins = 18,  Description = "Is ilani" },
            _                                => new ContributionReward { Type = type, BaseXP = 5,   BaseCoins = 2,   Description = "Katki" }
        };
    }
}
