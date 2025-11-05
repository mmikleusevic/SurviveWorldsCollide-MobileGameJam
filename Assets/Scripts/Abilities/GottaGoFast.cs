using System;
using Player;
using UnityEngine;

public class GottaGoFast : Ability
{
    public override string AbilityName { get; protected set; }
    public override int Level { get; protected set; }
    
    private float moveSpeedMultiplier;
    
    public override void Initialize(UpgradeData upgradeData)
    {
        Level = upgradeData.level;
        AbilityName = upgradeData.name;

        PlayerController playerController = GetComponentInParent<PlayerController>();
        playerController.GottaGoFast(upgradeData.moveSpeedMultiplier);
    }

    public override void Destroy()
    {
        PlayerController playerController = GetComponentInParent<PlayerController>();
        playerController.GottaGoFastRemove(moveSpeedMultiplier);
        
        Destroy(gameObject);
    }
}