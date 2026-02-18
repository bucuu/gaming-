using UnityEngine;
using UnityEngine.SceneManagement;
using KatkiEkonomisi.Network;

namespace KatkiEkonomisi.Core
{
    /// <summary>
    /// Uygulama açılışında sıralı başlatma:
    /// 1. APIManager
    /// 2. GameManager
    /// 3. CareerExpressManager
    /// 4. Login sayfasına yönlendir (token yoksa) veya ana sayfaya
    /// </summary>
    public class AppBootstrapper : MonoBehaviour
    {
        private const string AuthTokenKey = "auth_token";

        private void Start()
        {
            DontDestroyOnLoad(gameObject);
            Boot();
        }

        private void Boot()
        {
            Debug.Log("[Bootstrapper] Uygulama baslatiliyor...");

            string savedToken = PlayerPrefs.GetString(AuthTokenKey, "");

            if (!string.IsNullOrEmpty(savedToken))
            {
                APIManager.Instance.SetAuthToken(savedToken);
                SceneManager.LoadScene("MainScene");
            }
            else
            {
                SceneManager.LoadScene("LoginScene");
            }
        }

        public static void SaveToken(string token)
        {
            PlayerPrefs.SetString(AuthTokenKey, token);
            PlayerPrefs.Save();
        }

        public static void ClearToken()
        {
            PlayerPrefs.DeleteKey(AuthTokenKey);
            PlayerPrefs.Save();
        }
    }
}
