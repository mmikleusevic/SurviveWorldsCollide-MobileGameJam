using Player;
using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Upgrade Data")]
public class UpgradeData : ScriptableObject
{
    public string upgradeName;
    public string description;
    public Sprite icon;
    
    [Header("Ability Stats")]
    public float damage;
    public float cooldown;
    
    [Header("Player Modifiers")]
    public float moveSpeedMultiplier;
    
    [Header("Ability Reference")]
    public Ability prefab;
    public int level;
}