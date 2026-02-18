using System;
using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json;
using KatkiEkonomisi.Network;

namespace KatkiEkonomisi.Career
{
    [Serializable]
    public class JobListing
    {
        public string Id;
        public string Title;
        public string Company;
        public string Location;
        public bool   IsRemote;
        public string RequiredLevel; // Minimum level: Katilimci vb.
        public int    CoinCostToApply;
        public bool   IsPriority;    // Priority görünürlük gerektiriyor mu
        public DateTime PostedAt;
    }

    [Serializable]
    public class VIPEvent
    {
        public string   Id;
        public string   Title;
        public string   Description;
        public DateTime EventDate;
        public int      MaxSeats;
        public int      RemainingSeats;
        public int      CoinCostToJoin;
        public string   Location;
    }

    /// <summary>
    /// Career Express: sınırlı koltuklu iş ilanları ve VIP etkinlikleri yönetir.
    /// Coin harcayan kullanıcılar öncelik kazanır.
    /// </summary>
    public class CareerExpressManager : MonoBehaviour
    {
        public static CareerExpressManager Instance { get; private set; }

        public List<JobListing> CurrentJobs   { get; private set; } = new List<JobListing>();
        public List<VIPEvent>   CurrentEvents { get; private set; } = new List<VIPEvent>();

        public event Action OnDataRefreshed;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            RefreshData();
        }

        public void RefreshData()
        {
            APIManager.Instance.GetJobListings(json =>
            {
                if (json != null)
                {
                    CurrentJobs = JsonConvert.DeserializeObject<List<JobListing>>(json)
                                  ?? new List<JobListing>();
                }
                APIManager.Instance.GetVIPEvents(evJson =>
                {
                    if (evJson != null)
                        CurrentEvents = JsonConvert.DeserializeObject<List<VIPEvent>>(evJson)
                                        ?? new List<VIPEvent>();
                    OnDataRefreshed?.Invoke();
                });
            });
        }

        /// <summary>
        /// İş ilanına başvuru. CV boost veya priority visibility varsa öne geçer.
        /// </summary>
        public bool ApplyToJob(JobListing job, Action<bool, string> callback)
        {
            var user    = Core.GameManager.Instance.CurrentUser;
            var economy = Core.GameManager.Instance.EconomySystem;

            if (job.CoinCostToApply > 0)
            {
                bool paid = economy.TrySpendCoins(job.CoinCostToApply, $"Basvuru: {job.Title}");
                if (!paid) { callback(false, "Yetersiz Coin"); return false; }
            }

            bool isBoosted  = user.IsCVBoosted;
            string priority = isBoosted ? "ONCELIKLI" : "Normal";

            Debug.Log($"[CareerExpress] Basvuru gonderildi [{priority}]: {job.Title} @ {job.Company}");
            Core.GameManager.Instance.PersistUser();

            callback(true, $"Basvu­runuz {priority} olarak gonderildi!");
            return true;
        }

        public bool JoinVIPEvent(VIPEvent evt, Action<bool, string> callback)
        {
            var economy = Core.GameManager.Instance.EconomySystem;

            if (evt.RemainingSeats <= 0) { callback(false, "Koltuk kalmadi"); return false; }

            bool paid = economy.TrySpendCoins(evt.CoinCostToJoin, $"VIP Etkinlik: {evt.Title}");
            if (!paid) { callback(false, "Yetersiz Coin"); return false; }

            evt.RemainingSeats--;
            Core.GameManager.Instance.PersistUser();

            callback(true, $"VIP etkinlige katildiniz: {evt.Title}!");
            return true;
        }
    }
}
