using UnityEngine;
using UnityEngine.UI;
using TMPro;
using KatkiEkonomisi.Core;
using KatkiEkonomisi.Data;

namespace KatkiEkonomisi.UI
{
    /// <summary>
    /// Profil sayfası: kullanıcı bilgileri, rozetler, katkı istatistikleri.
    /// </summary>
    public class ProfileUI : MonoBehaviour
    {
        [Header("Profile Header")]
        [SerializeField] private Image           avatarImage;
        [SerializeField] private TextMeshProUGUI displayNameLabel;
        [SerializeField] private TextMeshProUGUI professionLabel;
        [SerializeField] private TextMeshProUGUI bioLabel;
        [SerializeField] private TextMeshProUGUI levelBadgeLabel;

        [Header("Stats")]
        [SerializeField] private TextMeshProUGUI totalXPLabel;
        [SerializeField] private TextMeshProUGUI coinsLabel;
        [SerializeField] private TextMeshProUGUI visibilityLabel;
        [SerializeField] private TextMeshProUGUI connectionsLabel;
        [SerializeField] private Slider          xpBar;

        [Header("Contribution Stats")]
        [SerializeField] private TextMeshProUGUI postCountLabel;
        [SerializeField] private TextMeshProUGUI mentoringCountLabel;
        [SerializeField] private TextMeshProUGUI eventsCountLabel;
        [SerializeField] private TextMeshProUGUI trainingCountLabel;
        [SerializeField] private TextMeshProUGUI referralCountLabel;

        [Header("Badges")]
        [SerializeField] private Transform       badgeContainer;
        [SerializeField] private GameObject      badgePrefab;

        private void OnEnable()
        {
            Populate();
        }

        private void Populate()
        {
            var user = GameManager.Instance.CurrentUser;
            var lvl  = GameManager.Instance.LevelSystem;

            displayNameLabel.text  = user.DisplayName;
            professionLabel.text   = user.Profession ?? "";
            bioLabel.text          = user.Bio ?? "";
            levelBadgeLabel.text   = lvl.GetLevelTitle(user.CurrentLevel);
            totalXPLabel.text      = $"{user.TotalXP:N0} XP";
            coinsLabel.text        = $"{user.Coins:N0} Coin";
            visibilityLabel.text   = $"{user.VisibilityScore} Gorunurluk";
            connectionsLabel.text  = $"{user.Connections.Count} Baglanti";
            xpBar.value            = user.LevelProgress();

            postCountLabel.text     = user.PostCount.ToString();
            mentoringCountLabel.text = user.MentoringSessionCount.ToString();
            eventsCountLabel.text   = user.EventsAttended.ToString();
            trainingCountLabel.text = user.TrainingGiven.ToString();
            referralCountLabel.text = user.ReferralsGiven.ToString();

            PopulateBadges(user);
        }

        private void PopulateBadges(UserData user)
        {
            foreach (Transform child in badgeContainer)
                Destroy(child.gameObject);

            foreach (var badge in user.Badges)
            {
                var go = Instantiate(badgePrefab, badgeContainer);
                var lbl = go.GetComponentInChildren<TextMeshProUGUI>();
                if (lbl != null) lbl.text = badge.Name;

                var tooltip = go.GetComponent<BadgeTooltip>();
                if (tooltip != null) tooltip.SetData(badge.Name, badge.Description);
            }
        }
    }
}
