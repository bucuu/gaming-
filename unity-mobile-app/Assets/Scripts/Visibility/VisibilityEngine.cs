using System;
using UnityEngine;
using KatkiEkonomisi.Data;

namespace KatkiEkonomisi.Visibility
{
    /// <summary>
    /// Kullanıcının görünürlük skorunu takip eder ve UI'ya bildirir.
    /// </summary>
    public class VisibilityEngine
    {
        private UserData _user;

        public event Action<int, int> OnVisibilityChanged; // (önceki, yeni)

        public VisibilityEngine(UserData user)
        {
            _user = user;
        }

        public void Recalculate()
        {
            int previous = _user.VisibilityScore;
            int updated  = AlgorithmScorer.CalculateVisibilityScore(_user);

            if (updated != previous)
            {
                _user.VisibilityScore = updated;
                OnVisibilityChanged?.Invoke(previous, updated);
                Debug.Log($"[VisibilityEngine] Skor guncellendi: {previous} -> {updated}");
            }
        }

        public string GetVisibilityTier()
        {
            return _user.VisibilityScore switch
            {
                >= 500 => "Cok Yuksek",
                >= 200 => "Yuksek",
                >= 80  => "Orta",
                >= 20  => "Dusuk",
                _      => "Baslangic"
            };
        }

        public int GetScore() => _user.VisibilityScore;
    }
}
