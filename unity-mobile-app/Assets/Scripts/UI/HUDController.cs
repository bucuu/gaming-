using UnityEngine;
using UnityEngine.UI;
using TMPro;
using KatkiEkonomisi.Core;
using KatkiEkonomisi.Data;

namespace KatkiEkonomisi.UI
{
    /// <summary>
    /// Ana ekranın üst HUD'ı: XP bar, Coin sayacı, Level rozeti, Görünürlük skoru.
    /// </summary>
    public class HUDController : MonoBehaviour
    {
        [Header("XP & Level")]
        [SerializeField] private Slider       xpProgressBar;
        [SerializeField] private TextMeshProUGUI levelLabel;
        [SerializeField] private TextMeshProUGUI xpLabel;

        [Header("Economy")]
        [SerializeField] private TextMeshProUGUI coinLabel;

        [Header("Visibility")]
        [SerializeField] private TextMeshProUGUI visibilityLabel;
        [SerializeField] private TextMeshProUGUI visibilityTierLabel;

        [Header("User")]
        [SerializeField] private TextMeshProUGUI usernameLabel;
        [SerializeField] private Image           avatarImage;

        private GameManager _gm;

        private void Start()
        {
            _gm = GameManager.Instance;

            // Sistem eventlerine abone ol
            _gm.LevelSystem.OnLevelUp            += OnLevelUp;
            _gm.EconomySystem.OnCoinsChanged     += OnCoinsChanged;
            _gm.VisibilityEngine.OnVisibilityChanged += OnVisibilityChanged;

            Refresh();
        }

        private void OnDestroy()
        {
            if (_gm == null) return;
            _gm.LevelSystem.OnLevelUp                -= OnLevelUp;
            _gm.EconomySystem.OnCoinsChanged         -= OnCoinsChanged;
            _gm.VisibilityEngine.OnVisibilityChanged -= OnVisibilityChanged;
        }

        private void Refresh()
        {
            var user = _gm.CurrentUser;

            usernameLabel.text       = user.DisplayName;
            levelLabel.text          = _gm.LevelSystem.GetLevelTitle(user.CurrentLevel);
            xpLabel.text             = $"{user.TotalXP} XP";
            xpProgressBar.value      = user.LevelProgress();
            coinLabel.text           = user.Coins.ToString("N0");
            visibilityLabel.text     = user.VisibilityScore.ToString();
            visibilityTierLabel.text = _gm.VisibilityEngine.GetVisibilityTier();
        }

        private void OnLevelUp(UserLevel previous, UserLevel next)
        {
            Refresh();
            // Level-up kutlama animasyonu tetikle
            LevelUpPopup.Show(_gm.LevelSystem.GetLevelTitle(next),
                              _gm.LevelSystem.GetLevelDescription(next));
        }

        private void OnCoinsChanged(int _, int newAmount)
        {
            coinLabel.text = newAmount.ToString("N0");
        }

        private void OnVisibilityChanged(int _, int newScore)
        {
            visibilityLabel.text     = newScore.ToString();
            visibilityTierLabel.text = _gm.VisibilityEngine.GetVisibilityTier();
        }
    }
}
