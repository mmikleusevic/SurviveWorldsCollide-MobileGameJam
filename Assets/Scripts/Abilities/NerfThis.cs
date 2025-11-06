using System.Collections.Generic;
using Extensions;
using Managers;
using Player;
using UnityEngine;

public class NerfThis : Ability
{
    public override string AbilityName { get; protected set; }
    public override int Level { get; protected set; }
    public override void Initialize(UpgradeData upgradeData)
    {
        AbilityName = upgradeData.upgradeName;
        Level = upgradeData.level;

        List<GameObject> activeEnemies = EnemyManager.Instance.GetActiveEnemies();
        
        foreach (GameObject enemyObj in activeEnemies)
        {
            if (enemyObj.TryGetComponent(out EnemyHealth enemyHealth))
            {
                enemyHealth.SetHealth(upgradeData.multiplier);
            }
        }
    }

    public override void Destroy()
    {
        Destroy(gameObject);
    }
}
