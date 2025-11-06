using System;
using System.Collections.Generic;
using System.Linq;
using Extensions;
using Managers;
using Player;
using UnityEngine;

public class Boomerang : Ability
{
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private float rotationSpeed;
    public override string AbilityName { get; protected set; }
    public override int Level { get; protected set; }

    private Player.Player player;
    private Transform currentTarget;
    private AudioClip sound;
    
    private BoomerangState boomerangState;
    private float damage;
    private float speed;
    private float range;
    private bool returning;
    
    private void Start()
    {
        player = GameManager.Instance.Player;
    }
    
    public override void Initialize(UpgradeData upgradeData)
    {
        damage = upgradeData.damage;
        speed = upgradeData.speed;
        range = upgradeData.range;
        Level = upgradeData.level;
        AbilityName = upgradeData.name;
        sound = upgradeData.sound;
    }

    void Update()
    {
        transform.Rotate(Vector3.forward * (rotationSpeed * Time.deltaTime));
        
        switch (boomerangState)
        {
            case BoomerangState.Searching:
                SearchForTarget();
                break;

            case BoomerangState.FlyingToTarget:
                MoveTowardsTarget();
                break;

            case BoomerangState.Returning:
                ReturnToPlayer();
                break;
        }
    }
    
    private void SearchForTarget()
    {
        transform.position = player.transform.position;

        Transform nearest = GetNearestEnemy(player.transform.position, range);

        if (nearest)
        {
            currentTarget = nearest;
            boomerangState = BoomerangState.FlyingToTarget;
        }
    }
    
    private void MoveTowardsTarget()
    {
        if (!currentTarget)
        {
            boomerangState = BoomerangState.Returning;
            return;
        }
        
        Vector2 direction = (currentTarget.position - transform.position).normalized;
        transform.position += (Vector3)(direction * (speed * Time.deltaTime));
        
        float distanceToTarget = Vector2.Distance(transform.position, currentTarget.position);
        if (distanceToTarget <= 0.1f)
        {
            boomerangState = BoomerangState.Returning;
            currentTarget = null;
        }
        
        float distanceToPlayer = Vector2.Distance(transform.position, player.transform.position);
        if (distanceToPlayer > range * 1.5f)
        {
            boomerangState = BoomerangState.Returning;
        }
    }
    
    private void ReturnToPlayer()
    {
        if (!player) return;
        
        Vector2 direction = (player.transform.position - transform.position).normalized;
        transform.position += (Vector3)(direction * (speed * Time.deltaTime));
        
        float distanceToPlayer = Vector2.Distance(transform.position, player.transform.position);
        if (distanceToPlayer <= 0.1f)
        {
            boomerangState = BoomerangState.Searching;
        }
    }
    
    
    public Transform GetNearestEnemy(Vector2 position, float maxRange)
    {
        Transform nearest = null;
        float nearestDistSqr = maxRange * maxRange;

        List<GameObject> activeEnemies = EnemyManager.Instance.GetActiveEnemies();

        for (int i = activeEnemies.Count - 1; i >= 0; i--)
        {
            float distSqr = (activeEnemies[i].transform.position - (Vector3)position).sqrMagnitude;
            if (distSqr < nearestDistSqr)
            {
                nearestDistSqr = distSqr;
                nearest = activeEnemies[i].transform;
            }
        }

        return nearest;
    }
    
    void OnTriggerEnter2D(Collider2D collision)
    {
        EnemyHealth enemy = collision.GetComponent<EnemyHealth>();
        if (enemy && currentTarget && enemy.transform == currentTarget)
        {
            SoundManager.Instance.PlaySfx(sound);
            enemy.TakeDamage(damage);
        }
    }

    public override void Destroy()
    {
        Destroy(gameObject);
    }
}

public enum BoomerangState 
{
    Searching,
    FlyingToTarget,
    Returning
}