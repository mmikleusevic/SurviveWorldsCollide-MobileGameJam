using System;
using System.Collections.Generic;
using Managers;
using Player;
using UnityEngine;

public class RotatingAbility : Ability
{
    public override string AbilityName { get; protected set; }
    public override int Level { get; protected set; }
    
    public float RotationSpeed { get; private set; }
    public float Damage { get; private set; }

    private AudioClip sound;
    private float timerMax;
    private float timer;
    
    public override void Initialize(UpgradeData upgradeData)
    {
        AbilityName = upgradeData.upgradeName;
        Level = upgradeData.level;
        RotationSpeed = upgradeData.speed;
        Damage = upgradeData.damage;
        sound = upgradeData.sound;
        timerMax = upgradeData.soundTimerMax;
        timer = timerMax;
    }

    private void Update()
    {
        transform.Rotate(0,0,RotationSpeed * Time.deltaTime);

        timer += Time.deltaTime;

        if (timer < timerMax) return;
        
        SoundManager.Instance.PlaySfx(sound);
        timer = 0;
    }

    public override void Destroy()
    {
        Destroy(gameObject);
    }
}
