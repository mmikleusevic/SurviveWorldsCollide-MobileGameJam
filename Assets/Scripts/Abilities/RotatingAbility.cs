using System;
using System.Collections.Generic;
using Player;
using UnityEngine;

public class RotatingAbility : Ability
{
    public override string AbilityName { get; protected set; }
    public override int Level { get; protected set; }
    
    public float RotationSpeed { get; private set; }
    public float Damage { get; private set; }
    
    public override void Initialize(UpgradeData upgradeData)
    {
        AbilityName = upgradeData.upgradeName;
        Level = upgradeData.level;
        RotationSpeed = upgradeData.speed;
        Damage = upgradeData.damage;
    }

    private void Update()
    {
        transform.Rotate(0,0,RotationSpeed * Time.deltaTime);
    }

    public override void Destroy()
    {
        Destroy(gameObject);
    }
}
