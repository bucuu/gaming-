using System;
using UnityEngine;
using KatkiEkonomisi.Data;

namespace KatkiEkonomisi.Core
{
    /// <summary>
    /// Coin ekonomisini yönetir: kazanma, harcama ve limit kontrolleri.
    /// </summary>
    public class EconomySystem
    {
        private UserData _user;

        public event Action<int, int> OnCoinsChanged; // (önceki, yeni)
        public event Action<string> OnPurchaseFailed;

        // Coin harcama fiyatları
        public static class Prices
        {
            public const int CVBoost7Days         = 150;
            public const int CVBoost30Days        = 400;
            public const int PriorityVisibility   = 100;
            public const int VIPEventEntry        = 250;
            public const int FeaturedProfile24h   = 80;
            public const int DirectMessageUnlock  = 30;
        }

        public EconomySystem(UserData user)
        {
            _user = user;
        }

        public void AddCoins(int amount)
        {
            if (amount <= 0) return;

            int previous = _user.Coins;
            _user.Coins += amount;
            OnCoinsChanged?.Invoke(previous, _user.Coins);
        }

        public bool TrySpendCoins(int amount, string reason = "")
        {
            if (_user.Coins < amount)
            {
                OnPurchaseFailed?.Invoke($"Yetersiz Coin. Gereken: {amount}, Mevcut: {_user.Coins}");
                return false;
            }

            int previous = _user.Coins;
            _user.Coins -= amount;
            Debug.Log($"[EconomySystem] {amount} Coin harcandi. Sebep: {reason}");
            OnCoinsChanged?.Invoke(previous, _user.Coins);
            return true;
        }

        public bool BoostCV(int durationDays)
        {
            int price = durationDays == 7 ? Prices.CVBoost7Days : Prices.CVBoost30Days;
            if (!TrySpendCoins(price, $"CV Boost {durationDays} gun")) return false;

            _user.IsCVBoosted   = true;
            _user.CVBoostExpiry = DateTime.UtcNow.AddDays(durationDays);
            Debug.Log($"[EconomySystem] CV {durationDays} gun boost edildi.");
            return true;
        }

        public bool BuyPriorityVisibility()
            => TrySpendCoins(Prices.PriorityVisibility, "Oncelikli Gorunurluk");

        public bool BuyVIPEventEntry()
            => TrySpendCoins(Prices.VIPEventEntry, "VIP Etkinlik Girisi");

        public bool BuyFeaturedProfile()
            => TrySpendCoins(Prices.FeaturedProfile24h, "One Cikan Profil 24h");

        public bool UnlockDirectMessage()
            => TrySpendCoins(Prices.DirectMessageUnlock, "Direkt Mesaj Acma");

        public void CheckAndExpireBoosts()
        {
            if (_user.IsCVBoosted && DateTime.UtcNow > _user.CVBoostExpiry)
            {
                _user.IsCVBoosted = false;
                Debug.Log("[EconomySystem] CV Boost suresi doldu.");
            }
        }
    }
}
