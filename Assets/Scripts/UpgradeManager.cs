using System;
using System.Collections.Generic;
using System.Linq;
using Managers;
using UI;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class UpgradeManager : MonoBehaviour
{
    public static UpgradeManager Instance { get; private set; }
    
    [SerializeField] private GameObject background;
    [SerializeField] private GameObject upgradePanel;
    [SerializeField] private Image backgroundImage;
    [SerializeField] private UpgradeUI upgradePrefab;
    [SerializeField] private List<UpgradeData> allUpgrades;
   
    public static bool HasSelectedFirstUpgrade { get; private set; }
    
    private void Awake()
    {
        Instance = this;
        HasSelectedFirstUpgrade = false; 
    }

    public void ShowUpgradePanel()
    {
        if (allUpgrades.Count == 0) return;

        foreach (Transform child in upgradePanel.transform)
        {
            Destroy(child.gameObject);
        }

        List<UpgradeData> possibleAbilities = GetPossibleRandomAbilityChoices();

        if (possibleAbilities.Count == 0) return;
        
        Time.timeScale = 0f;
        background.SetActive(true);
        upgradePanel.SetActive(true);
        backgroundImage.gameObject.SetActive(true);
        
        foreach (UpgradeData upgrade in possibleAbilities)
        {
            UpgradeUI upgradeUI = Instantiate(upgradePrefab, upgradePanel.transform);
            upgradeUI.Initialize(upgrade, OnUpgradeSelected);
        }
    }
    
    private List<UpgradeData> GetPossibleRandomAbilityChoices()
    {
        List<UpgradeData> allowedUpgrades = allUpgrades.Where(upgrade =>
        {
            if (upgrade.level == 1) return true;

            bool hasPreviousLevel = GameManager.Instance.Player.AbilityTracker.HasAbility(upgrade.upgradeName,upgrade.level - 1);

            return hasPreviousLevel;
            
        }).ToList();
        
        List<UpgradeData> upgradesToShow = allowedUpgrades.OrderBy(x => Random.value).Take(3).ToList();
        
        return upgradesToShow;
    }

    private void OnUpgradeSelected(UpgradeData upgrade)
    {
        allUpgrades.Remove(upgrade);
        
        HasSelectedFirstUpgrade = true; 
        
        Time.timeScale = 1f;
        background.SetActive(false);
        upgradePanel.SetActive(false);
        backgroundImage.gameObject.SetActive(false);
    }
}
