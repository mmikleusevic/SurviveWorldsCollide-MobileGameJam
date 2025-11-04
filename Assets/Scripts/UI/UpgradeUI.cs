using System;
using Managers;
using Player;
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
            
            upgradeButton.onClick.AddListener(() =>
            {
                ApplyUpgrade(data);
                OnUpgradeSelected(data);
            });
        }
        
        private void ApplyUpgrade(UpgradeData data)
        {
            Transform playerTransform = GameManager.Instance.Player.transform;
            
            if (data.level > 1)
            {
                foreach (Transform child in playerTransform)
                {
                    Ability abilityComponent = child.GetComponent<Ability>();
                    if (abilityComponent && 
                        abilityComponent.AbilityName == data.upgradeName && 
                        abilityComponent.Level == data.level - 1)
                    {
                        abilityComponent.Destroy();
                        break;
                    }
                }
            }
            
            Ability newAbility = Instantiate(data.prefab, playerTransform);
            newAbility.Initialize(data);
            
            AbilityTracker abilityTracker = playerTransform.GetComponent<AbilityTracker>();
            if (abilityTracker) abilityTracker.AddAbility(data, newAbility.gameObject);
        }

        private void OnDisable()
        {
            upgradeButton.onClick.RemoveAllListeners();
        }
    }
}