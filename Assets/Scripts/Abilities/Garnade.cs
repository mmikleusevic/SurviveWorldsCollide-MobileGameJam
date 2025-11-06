using System;
using System.Collections.Generic;
using Extensions;
using Managers;
using Player;
using UnityEngine;
using Random = UnityEngine.Random;

public class Garnade : Ability
{
    private float cooldown;
    private float range;
    private float damage;
    private float nextThrowTime;
        
    [SerializeField] private GrenadeProjectile projectilePrefab;
    
    private GameObject prefab;
    
    public override string AbilityName { get; protected set; }
    public override int Level { get; protected set; }
    public override void Initialize(UpgradeData upgradeData)
    {
        Level = upgradeData.level;
        AbilityName = upgradeData.name;
        range = upgradeData.range;
        damage = upgradeData.damage;
        cooldown = upgradeData.cooldown;
    }

    private void Update()
    {
        if (Time.time >= nextThrowTime)
        {
            nextThrowTime = Time.time + cooldown;
            ThrowGrenade();
        }
    }

    private void ThrowGrenade()
    {
        Transform nearestEnemy = GetNearestEnemy(GameManager.Instance.Player.transform.position, range);
        if (!nearestEnemy) return;

        GameObject garnadeObject = projectilePrefab.gameObject.GetObjectPooled();
        garnadeObject.transform.position = transform.position;
        garnadeObject.GetComponent<GrenadeProjectile>().Initialize(nearestEnemy.position, damage);
    } 
    
    private Transform GetNearestEnemy(Vector2 position, float maxRange)
    {
        Transform nearest = null;
        float nearestDistSqr = maxRange * maxRange;

        List<GameObject> activeEnemies = EnemyManager.Instance.GetActiveEnemies();

        for (int i = activeEnemies.Count - 1; i >= 0; i--)
        {
            if (!activeEnemies[i]) continue;
            
            float distSqr = (activeEnemies[i].transform.position - (Vector3)position).sqrMagnitude;
            if (distSqr < nearestDistSqr)
            {
                nearestDistSqr = distSqr;
                nearest = activeEnemies[i].transform;
            }
        }

        return nearest;
    }

    public override void Destroy()
    {
        Destroy(gameObject);
    }
}
