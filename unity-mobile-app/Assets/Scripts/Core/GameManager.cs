using UnityEngine;
using KatkiEkonomisi.Data;
using KatkiEkonomisi.Contribution;
using KatkiEkonomisi.Visibility;

namespace KatkiEkonomisi.Core
{
    /// <summary>
    /// Singleton game manager. Bootstraps all core systems and holds global state.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Systems")]
        public LevelSystem      LevelSystem      { get; private set; }
        public EconomySystem    EconomySystem    { get; private set; }
        public ContributionManager ContributionManager { get; private set; }
        public VisibilityEngine VisibilityEngine { get; private set; }

        public UserData CurrentUser { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            InitializeSystems();
        }

        private void InitializeSystems()
        {
            CurrentUser = SaveSystem.LoadUser();

            LevelSystem         = new LevelSystem(CurrentUser);
            EconomySystem       = new EconomySystem(CurrentUser);
            ContributionManager = new ContributionManager(CurrentUser, LevelSystem, EconomySystem);
            VisibilityEngine    = new VisibilityEngine(CurrentUser);

            Debug.Log($"[GameManager] Initialized. User: {CurrentUser.DisplayName} | Level: {CurrentUser.CurrentLevel}");
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused)
                PersistUser();
        }

        private void OnApplicationQuit()
        {
            PersistUser();
        }

        public void PersistUser()
        {
            SaveSystem.SaveUser(CurrentUser);
            Debug.Log("[GameManager] User data persisted.");
        }
    }
}
