using System;
using UnityEngine;
using KatkiEkonomisi.Core;
using KatkiEkonomisi.Contribution;

namespace KatkiEkonomisi.Network
{
    /// <summary>
    /// Kullanıcı bağlantı isteği gönderme ve kabul etme.
    /// Bağlantı kurulduğunda otomatik katkı kaydı açılır.
    /// </summary>
    public class UserConnection : MonoBehaviour
    {
        public event Action<string> OnConnectionAccepted; // targetUserId

        public void SendConnectionRequest(string targetUserId, Action<bool> callback)
        {
            APIManager.Instance.GetMyProfile(myProfile =>
            {
                if (myProfile == null) { callback(false); return; }

                // API çağrısı ile bağlantı isteği gönder
                Debug.Log($"[UserConnection] Baglanti istegi gonderildi: {targetUserId}");
                // Simülasyon: gerçek projeye network çağrısı eklenir
                callback(true);
            });
        }

        public void AcceptConnection(string fromUserId, Action<bool> callback)
        {
            var user = GameManager.Instance.CurrentUser;

            if (user.Connections.Contains(fromUserId))
            {
                callback(false);
                return;
            }

            user.Connections.Add(fromUserId);

            // Bağlantı kurma = katkı sayılır
            GameManager.Instance.ContributionManager
                .RecordContribution(ContributionType.NetworkConnect, 1.0f, $"Baglanti: {fromUserId}");

            GameManager.Instance.VisibilityEngine.Recalculate();
            GameManager.Instance.PersistUser();

            OnConnectionAccepted?.Invoke(fromUserId);
            callback(true);
        }
    }
}
