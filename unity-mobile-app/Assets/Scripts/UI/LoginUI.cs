using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using KatkiEkonomisi.Network;

namespace KatkiEkonomisi.UI
{
    public class LoginUI : MonoBehaviour
    {
        [Header("Login")]
        [SerializeField] private TMP_InputField emailInput;
        [SerializeField] private TMP_InputField passwordInput;
        [SerializeField] private Button         loginButton;

        [Header("Register")]
        [SerializeField] private TMP_InputField regUsernameInput;
        [SerializeField] private TMP_InputField regEmailInput;
        [SerializeField] private TMP_InputField regPasswordInput;
        [SerializeField] private Button         registerButton;

        [Header("Tabs")]
        [SerializeField] private GameObject loginPanel;
        [SerializeField] private GameObject registerPanel;
        [SerializeField] private Button     showLoginTab;
        [SerializeField] private Button     showRegisterTab;

        [Header("Feedback")]
        [SerializeField] private TextMeshProUGUI feedbackLabel;
        [SerializeField] private GameObject      loadingIndicator;

        private void Start()
        {
            loginButton.onClick.AddListener(OnLogin);
            registerButton.onClick.AddListener(OnRegister);
            showLoginTab.onClick.AddListener(() => { loginPanel.SetActive(true); registerPanel.SetActive(false); });
            showRegisterTab.onClick.AddListener(() => { loginPanel.SetActive(false); registerPanel.SetActive(true); });

            loginPanel.SetActive(true);
            registerPanel.SetActive(false);
        }

        private void OnLogin()
        {
            string email    = emailInput.text.Trim();
            string password = passwordInput.text;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ShowError("E-posta ve sifre gereklidir.");
                return;
            }

            SetLoading(true);
            APIManager.Instance.Login(email, password, (ok, msg) =>
            {
                SetLoading(false);
                if (ok)
                    SceneManager.LoadScene("MainScene");
                else
                    ShowError("Giris basarisiz. Bilgilerinizi kontrol edin.");
            });
        }

        private void OnRegister()
        {
            string username = regUsernameInput.text.Trim();
            string email    = regEmailInput.text.Trim();
            string password = regPasswordInput.text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ShowError("Tum alanlar zorunludur.");
                return;
            }

            SetLoading(true);
            APIManager.Instance.Register(username, email, password, (ok, msg) =>
            {
                SetLoading(false);
                if (ok)
                    ShowSuccess("Kayit basarili! Giris yapabilirsiniz.");
                else
                    ShowError("Kayit basarisiz. Lutfen tekrar deneyin.");
            });
        }

        private void ShowError(string msg)
        {
            feedbackLabel.color = Color.red;
            feedbackLabel.text  = msg;
        }

        private void ShowSuccess(string msg)
        {
            feedbackLabel.color = Color.green;
            feedbackLabel.text  = msg;
        }

        private void SetLoading(bool isLoading)
        {
            loadingIndicator.SetActive(isLoading);
            loginButton.interactable    = !isLoading;
            registerButton.interactable = !isLoading;
        }
    }
}
