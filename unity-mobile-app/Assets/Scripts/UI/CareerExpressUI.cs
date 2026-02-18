using UnityEngine;
using UnityEngine.UI;
using TMPro;
using KatkiEkonomisi.Core;

namespace KatkiEkonomisi.UI
{
    /// <summary>
    /// Career Express paneli: CV boost, VIP etkinlik, öncelikli görünürlük satın alma.
    /// </summary>
    public class CareerExpressUI : MonoBehaviour
    {
        [Header("CV Boost")]
        [SerializeField] private Button          boostCV7DaysButton;
        [SerializeField] private Button          boostCV30DaysButton;
        [SerializeField] private TextMeshProUGUI cvBoostStatusLabel;

        [Header("Priority Visibility")]
        [SerializeField] private Button          priorityVisibilityButton;

        [Header("VIP Event")]
        [SerializeField] private Button          vipEventButton;

        [Header("Featured Profile")]
        [SerializeField] private Button          featuredProfileButton;

        [Header("Feedback")]
        [SerializeField] private TextMeshProUGUI feedbackLabel;

        private EconomySystem _economy;

        private void Start()
        {
            _economy = GameManager.Instance.EconomySystem;
            _economy.OnPurchaseFailed += ShowError;

            boostCV7DaysButton.onClick.AddListener(()  => OnBoostCV(7));
            boostCV30DaysButton.onClick.AddListener(() => OnBoostCV(30));
            priorityVisibilityButton.onClick.AddListener(OnPriorityVisibility);
            vipEventButton.onClick.AddListener(OnVIPEvent);
            featuredProfileButton.onClick.AddListener(OnFeaturedProfile);

            UpdateCVStatus();
        }

        private void OnDestroy()
        {
            if (_economy != null)
                _economy.OnPurchaseFailed -= ShowError;
        }

        private void OnBoostCV(int days)
        {
            bool success = _economy.BoostCV(days);
            if (success)
            {
                UpdateCVStatus();
                ShowSuccess($"CV'niz {days} gun boyunca one cikartildi!");
                GameManager.Instance.VisibilityEngine.Recalculate();
                GameManager.Instance.PersistUser();
            }
        }

        private void OnPriorityVisibility()
        {
            bool success = _economy.BuyPriorityVisibility();
            if (success)
                ShowSuccess("Oncelikli gorunurluk aktiflestirildi!");
        }

        private void OnVIPEvent()
        {
            bool success = _economy.BuyVIPEventEntry();
            if (success)
                ShowSuccess("VIP etkinlige giris satin alindi!");
        }

        private void OnFeaturedProfile()
        {
            bool success = _economy.BuyFeaturedProfile();
            if (success)
                ShowSuccess("Profiliniz 24 saat one cikartildi!");
        }

        private void UpdateCVStatus()
        {
            var user = GameManager.Instance.CurrentUser;
            if (user.IsCVBoosted)
                cvBoostStatusLabel.text = $"Aktif - {user.CVBoostExpiry:dd MMM yyyy} tarihine kadar";
            else
                cvBoostStatusLabel.text = "Boost aktif degil";
        }

        private void ShowSuccess(string msg)
        {
            feedbackLabel.color = Color.green;
            feedbackLabel.text  = msg;
            CancelInvoke(nameof(ClearFeedback));
            Invoke(nameof(ClearFeedback), 3f);
        }

        private void ShowError(string msg)
        {
            feedbackLabel.color = Color.red;
            feedbackLabel.text  = msg;
            CancelInvoke(nameof(ClearFeedback));
            Invoke(nameof(ClearFeedback), 3f);
        }

        private void ClearFeedback() => feedbackLabel.text = "";
    }
}
