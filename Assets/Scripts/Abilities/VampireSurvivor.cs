using Player;
using UnityEngine;

public class VampireSurvivor : Ability
{
    public override string AbilityName { get; protected set; }
    public override int Level { get; protected set; }
    public float LifestealMultiplier { get; private set; }
    
    public override void Initialize(UpgradeData upgradeData)
    {
        AbilityName = upgradeData.upgradeName;
        Level = upgradeData.level;
        LifestealMultiplier = upgradeData.multiplier;
    }

    public override void Destroy()
    {
        Destroy(gameObject);
    }
}
