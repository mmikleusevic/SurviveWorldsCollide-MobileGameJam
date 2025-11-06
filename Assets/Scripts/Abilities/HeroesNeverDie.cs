using DefaultNamespace;
using Managers;
using Player;
using UnityEngine;

public class HeroesNeverDie : Ability
{
    public override string AbilityName { get; protected set; }
    public override int Level { get; protected set; }
    public override void Initialize(UpgradeData upgradeData)
    {
        AbilityName = upgradeData.upgradeName;
        Level = upgradeData.level;
        
        PlayerHealth playerHealth = GameManager.Instance?.Player?.PlayerHealth;
        playerHealth?.MultiplyMaxHP(upgradeData.multiplier);
    }

    public override void Destroy()
    {
        Destroy(gameObject);
    }
}
