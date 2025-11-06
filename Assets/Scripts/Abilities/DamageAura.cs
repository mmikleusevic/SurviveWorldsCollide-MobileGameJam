using System;
using System.Collections.Generic;
using Managers;
using Player;
using UnityEngine;

public class DamageAura : Ability
{
    public override string AbilityName { get; protected set; }
    public override int Level { get; protected set; }
    
    private float damagePerSecond;
    private float tickRate = 1f;
    private float soundTimer;
    private float soundTimerMax;
    private AudioClip sound;

    private readonly Dictionary<EnemyHealth, float> nextDamageTime = new Dictionary<EnemyHealth, float>();
    
    public override void Initialize(UpgradeData upgradeData)
    {
        damagePerSecond = upgradeData.damage;
        tickRate = upgradeData.cooldown;
        Level = upgradeData.level;
        AbilityName = upgradeData.name;
        sound = upgradeData.sound;
        soundTimerMax = upgradeData.soundTimerMax;
        soundTimer = soundTimerMax;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out EnemyHealth enemy))
        {
            if (!nextDamageTime.ContainsKey(enemy)) nextDamageTime.Add(enemy, Time.time + tickRate);
            enemy.OnEnemyDead += RemoveEnemyFromAura;
        }
    }

    private void RemoveEnemyFromAura(EnemyHealth enemy)
    {
        nextDamageTime.Remove(enemy);
        enemy.OnEnemyDead -= RemoveEnemyFromAura;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.TryGetComponent(out EnemyHealth enemy))
        {
            nextDamageTime.Remove(enemy);
            enemy.OnEnemyDead -= RemoveEnemyFromAura;
        }
    }

    private void Update()
    {
        float currentTime = Time.time;
        soundTimer += Time.deltaTime;

        if (soundTimer > soundTimerMax)
        {
            soundTimer = 0;
            SoundManager.Instance.PlaySfx(sound);
        }
        
        List<EnemyHealth> enemies = new List<EnemyHealth>(nextDamageTime.Keys);

        foreach (EnemyHealth enemy in enemies)
        {
            if (!enemy)
            {
                nextDamageTime.Remove(enemy);
                continue;
            }
            if (!nextDamageTime.ContainsKey(enemy)) continue;
            if (currentTime < nextDamageTime[enemy]) continue;
            
            enemy.TakeDamage(damagePerSecond);

            if (nextDamageTime.ContainsKey(enemy))
            {
                nextDamageTime[enemy] = currentTime + tickRate;
            }
        }
    }

    public override void Destroy()
    {
        Destroy(gameObject);
    }
}
