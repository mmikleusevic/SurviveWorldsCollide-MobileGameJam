using Player;
using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Upgrade Data")]
public class UpgradeData : ScriptableObject
{
    public string upgradeName;
    public string description;
    public int level;
    public Sprite icon;
    
    [Header("Ability Stats")]
    public float damage;
    public float cooldown;
    public float range;
    public float speed;
    public float soundTimerMax;
    
    [Header("Player Modifiers")]
    public float multiplier;
    
    [Header("Ability Reference")]
    public Ability prefab;
    public AudioClip sound;
}