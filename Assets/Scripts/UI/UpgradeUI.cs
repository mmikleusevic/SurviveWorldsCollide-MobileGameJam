using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class UpgradeUI : MonoBehaviour
    {
        [SerializeField] private Button upgradeButton;
        [SerializeField] private Image iconImage;
        [SerializeField] private TextMeshProUGUI title;
        [SerializeField] private TextMeshProUGUI level;
        [SerializeField] private TextMeshProUGUI description;
        
        public void Initialize(UpgradeData data, Action<UpgradeData> OnUpgradeSelected)
        {
            title.text = data.upgradeName;
            description.text = data.description;
            level.text = "Level: " + data.level;
            iconImage.sprite = data.icon;
            
            //TODO instantiate upgrade
            
            upgradeButton.onClick.AddListener(() => OnUpgradeSelected(data));
        }

        private void OnDisable()
        {
            upgradeButton.onClick.RemoveAllListeners();
        }
    }
}