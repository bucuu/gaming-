using UnityEngine;
using UnityEngine.UI;

namespace KatkiEkonomisi.UI
{
    /// <summary>
    /// Alt navigasyon çubuğunu yönetir: Anasayfa, Keşfet, Katkı Yap, Career, Profil.
    /// </summary>
    public class NavigationManager : MonoBehaviour
    {
        public static NavigationManager Instance { get; private set; }

        [Header("Screens")]
        [SerializeField] private GameObject homeScreen;
        [SerializeField] private GameObject exploreScreen;
        [SerializeField] private GameObject contributeScreen;
        [SerializeField] private GameObject careerScreen;
        [SerializeField] private GameObject profileScreen;

        [Header("Nav Buttons")]
        [SerializeField] private Button homeButton;
        [SerializeField] private Button exploreButton;
        [SerializeField] private Button contributeButton;
        [SerializeField] private Button careerButton;
        [SerializeField] private Button profileButton;

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            homeButton.onClick.AddListener(()       => ShowScreen(homeScreen));
            exploreButton.onClick.AddListener(()    => ShowScreen(exploreScreen));
            contributeButton.onClick.AddListener(() => ShowScreen(contributeScreen));
            careerButton.onClick.AddListener(()     => ShowScreen(careerScreen));
            profileButton.onClick.AddListener(()    => ShowScreen(profileScreen));

            ShowScreen(homeScreen);
        }

        private void ShowScreen(GameObject target)
        {
            homeScreen.SetActive(homeScreen == target);
            exploreScreen.SetActive(exploreScreen == target);
            contributeScreen.SetActive(contributeScreen == target);
            careerScreen.SetActive(careerScreen == target);
            profileScreen.SetActive(profileScreen == target);
        }

        public void GoToCareer() => ShowScreen(careerScreen);
        public void GoToProfile() => ShowScreen(profileScreen);
        public void GoToContribute() => ShowScreen(contributeScreen);
    }
}
