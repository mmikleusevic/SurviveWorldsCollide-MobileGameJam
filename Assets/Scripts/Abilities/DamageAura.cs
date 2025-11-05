using System;
using System.Collections.Generic;
using Player;
using UnityEngine;

public class DamageAura : Ability
{
    public override string AbilityName { get; protected set; }
    public override int Level { get; protected set; }
    
    private float damagePerSecond;
    private float tickRate = 1f;

    private readonly Dictionary<EnemyHealth, float> nextDamageTime = new Dictionary<EnemyHealth, float>();
    
    public override void Initialize(UpgradeData upgradeData)
    {
        damagePerSecond = upgradeData.damage;
        tickRate = upgradeData.cooldown;
        Level = upgradeData.level;
        AbilityName = upgradeData.name;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out EnemyHealth enemy))
        {
            if (!nextDamageTime.ContainsKey(enemy)) nextDamageTime.Add(enemy, Time.time + tickRate);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.TryGetComponent(out EnemyHealth enemy))
        {
            nextDamageTime.Remove(enemy);
        }
    }

    private void Update()
    {
        float currentTime = Time.time;
        
        List<EnemyHealth> enemies = new List<EnemyHealth>(nextDamageTime.Keys);

        foreach (EnemyHealth enemy in enemies)
        {
            if (!enemy)
            {
                nextDamageTime.Remove(enemy);
                continue;
            }
            
            if (currentTime < nextDamageTime[enemy]) return;
            
            enemy.TakeDamage(damagePerSecond);

            nextDamageTime[enemy] = currentTime + tickRate;
        }
    }

    public override void Destroy()
    {
        Destroy(gameObject);
    }
}
