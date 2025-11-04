using System;
using System.Collections.Generic;
using System.Linq;
using UI;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class UpgradeManager : MonoBehaviour
{
    public static UpgradeManager Instance { get; private set; }

    [SerializeField] private GameObject upgradePanel;
    [SerializeField] private UpgradeUI upgradePrefab;
    [SerializeField] private List<UpgradeData> allUpgrades;
    
    private bool isLevelUpActive;
    
    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        ShowUpgradePanel();
    }

    public void ShowUpgradePanel()
    {
        if (allUpgrades.Count == 0) return;
        
        Time.timeScale = 0f;
        upgradePanel.SetActive(true);
        isLevelUpActive = true;

        foreach (Transform child in upgradePanel.transform)
        {
            Destroy(child.gameObject);
        }

        List<UpgradeData> upgradesToShow = allUpgrades.OrderBy(x => Random.value).Take(3).ToList();
        
        foreach (UpgradeData upgrade in upgradesToShow)
        {
            UpgradeUI upgradeUI = Instantiate(upgradePrefab, upgradePanel.transform);
            upgradeUI.Initialize(upgrade, OnUpgradeSelected);
        }
    }

    private void OnUpgradeSelected(UpgradeData upgrade)
    {
        allUpgrades.Remove(upgrade);
        
        isLevelUpActive = false;
        Time.timeScale = 1f;
        upgradePanel.SetActive(false);
    }
}
