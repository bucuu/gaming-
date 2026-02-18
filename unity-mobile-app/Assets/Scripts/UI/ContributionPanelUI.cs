using UnityEngine;
using UnityEngine.UI;
using TMPro;
using KatkiEkonomisi.Core;
using KatkiEkonomisi.Contribution;

namespace KatkiEkonomisi.UI
{
    /// <summary>
    /// Kullanıcının eylem yapabileceği panel.
    /// Her buton bir katkı tipi tetikler.
    /// </summary>
    public class ContributionPanelUI : MonoBehaviour
    {
        [Header("Action Buttons")]
        [SerializeField] private Button postButton;
        [SerializeField] private Button mentoringButton;
        [SerializeField] private Button eventButton;
        [SerializeField] private Button trainingButton;
        [SerializeField] private Button cvUploadButton;
        [SerializeField] private Button referralButton;

        [Header("Reward Preview")]
        [SerializeField] private TextMeshProUGUI previewXPLabel;
        [SerializeField] private TextMeshProUGUI previewCoinLabel;

        [Header("Reward Animation")]
        [SerializeField] private GameObject rewardPopupPrefab;
        [SerializeField] private Transform  rewardSpawnPoint;

        private ContributionManager _cm;

        private void Start()
        {
            _cm = GameManager.Instance.ContributionManager;
            _cm.OnContributionCompleted += OnContributionDone;
            _cm.OnBadgeEarned           += OnBadgeEarned;

            postButton.onClick.AddListener(()  => Submit(ContributionType.Post));
            mentoringButton.onClick.AddListener(() => Submit(ContributionType.Mentoring));
            eventButton.onClick.AddListener(()  => Submit(ContributionType.EventAttendance));
            trainingButton.onClick.AddListener(() => Submit(ContributionType.TrainingGiven));
            cvUploadButton.onClick.AddListener(() => Submit(ContributionType.CVUpload));
            referralButton.onClick.AddListener(() => Submit(ContributionType.Referral));
        }

        private void OnDestroy()
        {
            if (_cm == null) return;
            _cm.OnContributionCompleted -= OnContributionDone;
            _cm.OnBadgeEarned           -= OnBadgeEarned;
        }

        private void Submit(ContributionType type)
        {
            _cm.RecordContribution(type);

            // Görünürlüğü yeniden hesapla
            GameManager.Instance.VisibilityEngine.Recalculate();
            GameManager.Instance.PersistUser();
        }

        private void OnContributionDone(ContributionType type, int xp, int coins)
        {
            // Floating reward popup göster
            if (rewardPopupPrefab != null && rewardSpawnPoint != null)
            {
                var popup = Instantiate(rewardPopupPrefab, rewardSpawnPoint.position, Quaternion.identity);
                var label = popup.GetComponentInChildren<TextMeshProUGUI>();
                if (label != null)
                    label.text = $"+{xp} XP  +{coins} Coin";
                Destroy(popup, 2.5f);
            }
        }

        private void OnBadgeEarned(Data.Badge badge)
        {
            // Badge kazanıldı bildirimi - Toast veya bildirim paneli
            Debug.Log($"[ContributionPanelUI] Rozet: {badge.Name}");
            // BadgeNotificationUI.Show(badge); // ileride eklenebilir
        }

        public void ShowRewardPreview(ContributionType type)
        {
            var user = GameManager.Instance.CurrentUser;
            var (xp, coins) = RewardCalculator.Calculate(type, user);
            previewXPLabel.text   = $"+{xp} XP";
            previewCoinLabel.text = $"+{coins} Coin";
        }
    }
}
