using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using KatkiEkonomisi.Career;

namespace KatkiEkonomisi.UI
{
    /// <summary>
    /// Career Express iş ilanları ve VIP etkinlik listesi.
    /// </summary>
    public class CareerListUI : MonoBehaviour
    {
        [Header("Tabs")]
        [SerializeField] private Button jobsTabButton;
        [SerializeField] private Button eventsTabButton;
        [SerializeField] private GameObject jobsPanel;
        [SerializeField] private GameObject eventsPanel;

        [Header("Job List")]
        [SerializeField] private Transform  jobContainer;
        [SerializeField] private GameObject jobCardPrefab;

        [Header("Event List")]
        [SerializeField] private Transform  eventContainer;
        [SerializeField] private GameObject eventCardPrefab;

        [Header("Feedback")]
        [SerializeField] private TextMeshProUGUI feedbackLabel;

        private void Start()
        {
            jobsTabButton.onClick.AddListener(ShowJobs);
            eventsTabButton.onClick.AddListener(ShowEvents);

            CareerExpressManager.Instance.OnDataRefreshed += PopulateLists;
            CareerExpressManager.Instance.RefreshData();

            ShowJobs();
        }

        private void OnDestroy()
        {
            if (CareerExpressManager.Instance != null)
                CareerExpressManager.Instance.OnDataRefreshed -= PopulateLists;
        }

        private void ShowJobs()
        {
            jobsPanel.SetActive(true);
            eventsPanel.SetActive(false);
        }

        private void ShowEvents()
        {
            jobsPanel.SetActive(false);
            eventsPanel.SetActive(true);
        }

        private void PopulateLists()
        {
            PopulateJobs(CareerExpressManager.Instance.CurrentJobs);
            PopulateEvents(CareerExpressManager.Instance.CurrentEvents);
        }

        private void PopulateJobs(List<JobListing> jobs)
        {
            foreach (Transform c in jobContainer) Destroy(c.gameObject);

            foreach (var job in jobs)
            {
                var card = Instantiate(jobCardPrefab, jobContainer);

                card.transform.Find("Title")?.GetComponent<TextMeshProUGUI>()
                    ?.SetText(job.Title);
                card.transform.Find("Company")?.GetComponent<TextMeshProUGUI>()
                    ?.SetText(job.Company);
                card.transform.Find("Location")?.GetComponent<TextMeshProUGUI>()
                    ?.SetText(job.IsRemote ? "Remote" : job.Location);
                card.transform.Find("CoinCost")?.GetComponent<TextMeshProUGUI>()
                    ?.SetText(job.CoinCostToApply > 0 ? $"{job.CoinCostToApply} Coin" : "Ucretsiz");

                var applyBtn = card.transform.Find("ApplyButton")?.GetComponent<Button>();
                if (applyBtn != null)
                {
                    var capturedJob = job;
                    applyBtn.onClick.AddListener(() =>
                        CareerExpressManager.Instance.ApplyToJob(capturedJob, (ok, msg) =>
                        {
                            feedbackLabel.color = ok ? Color.green : Color.red;
                            feedbackLabel.text  = msg;
                            Invoke(nameof(ClearFeedback), 3f);
                        }));
                }
            }
        }

        private void PopulateEvents(List<VIPEvent> events)
        {
            foreach (Transform c in eventContainer) Destroy(c.gameObject);

            foreach (var evt in events)
            {
                var card = Instantiate(eventCardPrefab, eventContainer);

                card.transform.Find("Title")?.GetComponent<TextMeshProUGUI>()
                    ?.SetText(evt.Title);
                card.transform.Find("Date")?.GetComponent<TextMeshProUGUI>()
                    ?.SetText(evt.EventDate.ToString("dd MMM yyyy"));
                card.transform.Find("Seats")?.GetComponent<TextMeshProUGUI>()
                    ?.SetText($"{evt.RemainingSeats}/{evt.MaxSeats} koltuk");
                card.transform.Find("CoinCost")?.GetComponent<TextMeshProUGUI>()
                    ?.SetText($"{evt.CoinCostToJoin} Coin");

                var joinBtn = card.transform.Find("JoinButton")?.GetComponent<Button>();
                if (joinBtn != null)
                {
                    var capturedEvt = evt;
                    joinBtn.onClick.AddListener(() =>
                        CareerExpressManager.Instance.JoinVIPEvent(capturedEvt, (ok, msg) =>
                        {
                            feedbackLabel.color = ok ? Color.green : Color.red;
                            feedbackLabel.text  = msg;
                            if (ok) PopulateEvents(CareerExpressManager.Instance.CurrentEvents);
                            Invoke(nameof(ClearFeedback), 3f);
                        }));
                }
            }
        }

        private void ClearFeedback() => feedbackLabel.text = "";
    }
}
