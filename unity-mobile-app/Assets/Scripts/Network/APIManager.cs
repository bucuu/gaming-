using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;
using Newtonsoft.Json;
using KatkiEkonomisi.Data;

namespace KatkiEkonomisi.Network
{
    /// <summary>
    /// Backend ile REST API iletişimini yönetir.
    /// Auth token bearer ile güvenli istekler gönderir.
    /// </summary>
    public class APIManager : MonoBehaviour
    {
        public static APIManager Instance { get; private set; }

        [Header("API Config")]
        [SerializeField] private string baseUrl = "https://api.katkiekonomisi.com/v1";

        private string _authToken;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void SetAuthToken(string token) => _authToken = token;

        // ────────── Auth ──────────

        public void Login(string email, string password, Action<bool, string> callback)
        {
            var body = JsonConvert.SerializeObject(new { email, password });
            StartCoroutine(Post("/auth/login", body, (ok, json) =>
            {
                if (!ok) { callback(false, "Giris basarisiz"); return; }
                var resp = JsonConvert.DeserializeAnonymousType(json, new { token = "" });
                _authToken = resp.token;
                callback(true, _authToken);
            }));
        }

        public void Register(string username, string email, string password, Action<bool, string> callback)
        {
            var body = JsonConvert.SerializeObject(new { username, email, password });
            StartCoroutine(Post("/auth/register", body, (ok, json) =>
                callback(ok, ok ? "Kayit basarili" : "Kayit basarisiz")));
        }

        // ────────── User Profile ──────────

        public void GetMyProfile(Action<UserData> callback)
        {
            StartCoroutine(Get("/users/me", (ok, json) =>
            {
                if (!ok) { callback(null); return; }
                var data = JsonConvert.DeserializeObject<UserData>(json);
                callback(data);
            }));
        }

        public void SyncUserData(UserData data, Action<bool> callback)
        {
            var body = JsonConvert.SerializeObject(data);
            StartCoroutine(Post("/users/me/sync", body, (ok, _) => callback(ok)));
        }

        // ────────── Feed ──────────

        public void GetFeed(int page, int pageSize, Action<string> callback)
        {
            StartCoroutine(Get($"/feed?page={page}&size={pageSize}", (ok, json) =>
                callback(ok ? json : null)));
        }

        // ────────── Career Express ──────────

        public void GetJobListings(Action<string> callback)
        {
            StartCoroutine(Get("/career/jobs", (ok, json) =>
                callback(ok ? json : null)));
        }

        public void GetVIPEvents(Action<string> callback)
        {
            StartCoroutine(Get("/career/vip-events", (ok, json) =>
                callback(ok ? json : null)));
        }

        // ────────── HTTP Helpers ──────────

        private IEnumerator Get(string endpoint, Action<bool, string> callback)
        {
            using var req = UnityWebRequest.Get(baseUrl + endpoint);
            SetHeaders(req);
            yield return req.SendWebRequest();
            HandleResponse(req, callback);
        }

        private IEnumerator Post(string endpoint, string body, Action<bool, string> callback)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(body);
            using var req = new UnityWebRequest(baseUrl + endpoint, "POST")
            {
                uploadHandler   = new UploadHandlerRaw(bytes),
                downloadHandler = new DownloadHandlerBuffer()
            };
            req.SetRequestHeader("Content-Type", "application/json");
            SetHeaders(req);
            yield return req.SendWebRequest();
            HandleResponse(req, callback);
        }

        private void SetHeaders(UnityWebRequest req)
        {
            req.SetRequestHeader("Accept", "application/json");
            if (!string.IsNullOrEmpty(_authToken))
                req.SetRequestHeader("Authorization", $"Bearer {_authToken}");
        }

        private static void HandleResponse(UnityWebRequest req, Action<bool, string> callback)
        {
            bool ok = req.result == UnityWebRequest.Result.Success;
            if (!ok)
                Debug.LogWarning($"[APIManager] Hata: {req.error} - {req.url}");
            callback(ok, req.downloadHandler?.text ?? "");
        }
    }
}
