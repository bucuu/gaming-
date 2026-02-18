using System.Collections;
using UnityEngine;
using TMPro;
using DG.Tweening; // DoTween for animations (add to packages if desired)

namespace KatkiEkonomisi.UI
{
    /// <summary>
    /// Level-up kutlama popup'ı. Singleton pattern ile herhangi bir yerden tetiklenebilir.
    /// </summary>
    public class LevelUpPopup : MonoBehaviour
    {
        public static LevelUpPopup Instance { get; private set; }

        [SerializeField] private GameObject      popupPanel;
        [SerializeField] private TextMeshProUGUI newLevelLabel;
        [SerializeField] private TextMeshProUGUI descriptionLabel;
        [SerializeField] private ParticleSystem  celebrationParticles;
        [SerializeField] private float           displayDuration = 3.5f;

        private void Awake()
        {
            Instance = this;
            popupPanel.SetActive(false);
        }

        public static void Show(string levelTitle, string description)
        {
            if (Instance == null)
            {
                Debug.LogWarning("[LevelUpPopup] Instance bulunamadi.");
                return;
            }
            Instance.StartCoroutine(Instance.ShowRoutine(levelTitle, description));
        }

        private IEnumerator ShowRoutine(string levelTitle, string description)
        {
            newLevelLabel.text   = levelTitle;
            descriptionLabel.text = description;

            popupPanel.SetActive(true);
            celebrationParticles?.Play();

            // Basit scale-in animasyonu
            popupPanel.transform.localScale = Vector3.zero;
            float elapsed = 0f;
            while (elapsed < 0.3f)
            {
                elapsed += Time.deltaTime;
                popupPanel.transform.localScale = Vector3.Lerp(
                    Vector3.zero, Vector3.one, elapsed / 0.3f);
                yield return null;
            }
            popupPanel.transform.localScale = Vector3.one;

            yield return new WaitForSeconds(displayDuration);

            // Scale-out
            elapsed = 0f;
            while (elapsed < 0.2f)
            {
                elapsed += Time.deltaTime;
                popupPanel.transform.localScale = Vector3.Lerp(
                    Vector3.one, Vector3.zero, elapsed / 0.2f);
                yield return null;
            }

            popupPanel.SetActive(false);
        }
    }
}
