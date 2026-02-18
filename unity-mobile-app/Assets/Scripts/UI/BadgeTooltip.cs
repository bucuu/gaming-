using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

namespace KatkiEkonomisi.UI
{
    public class BadgeTooltip : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private GameObject      tooltipPanel;
        [SerializeField] private TextMeshProUGUI tooltipTitle;
        [SerializeField] private TextMeshProUGUI tooltipDesc;

        private string _title;
        private string _description;

        public void SetData(string title, string description)
        {
            _title       = title;
            _description = description;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            tooltipTitle.text = _title;
            tooltipDesc.text  = _description;
            tooltipPanel.SetActive(!tooltipPanel.activeSelf);
        }
    }
}
