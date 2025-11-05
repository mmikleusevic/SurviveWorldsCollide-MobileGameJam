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
    
    private BoomerangState boomerangState;
    private float damage;
    private float speed;
    private bool returning;
    
    private void Start()
    {
        player = GameManager.Instance.Player;
    }
    
    public override void Initialize(UpgradeData upgradeData)
    {
        damage = upgradeData.damage;
        speed = upgradeData.speed;
        Level = upgradeData.level;
        AbilityName = upgradeData.name;
    }

    void Update()
    {
        switch (boomerangState)
        {
            case BoomerangState.Searching:
                FindNewTarget();
                break;

            case BoomerangState.FlyingToTarget:
                MoveTowardsTarget();
                break;

            case BoomerangState.Returning:
                ReturnToPlayer();
                break;
        }
        
        transform.Rotate(Vector3.forward * (rotationSpeed * Time.deltaTime));
    }
    
    private void FindNewTarget()
    {
        if (player) gameObject.transform.position = player.transform.position;
        
        List<GameObject> enemies = EnemyManager.Instance.GetActiveEnemies();
        if (enemies.Count == 0) return;

        GameObject nearest = enemies
            .OrderBy(e => Vector2.Distance(transform.position, e.transform.position))
            .FirstOrDefault();

        if (nearest)
        {
            currentTarget = nearest.transform;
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

        Vector2 dir = ((Vector2)currentTarget.position - rb.position).normalized;
        rb.MovePosition(rb.position + dir * (speed * Time.deltaTime));
        
        float dist = Vector2.Distance(rb.position, currentTarget.position);
        if (dist < 0.5f)
        {
            EnemyHealth enemy = currentTarget.GetComponent<EnemyHealth>();
            if (enemy) enemy.TakeDamage(damage);

            currentTarget = null;
            boomerangState = BoomerangState.Returning;
        }
    }
    
    private void ReturnToPlayer()
    {
        if (!player) return;

        Vector2 dir = ((Vector2)player.transform.position - rb.position).normalized;
        rb.MovePosition(rb.position + dir * (speed * Time.deltaTime));

        float dist = Vector2.Distance(rb.position, player.transform.position);
        if (dist < 0.5f)
        {
            boomerangState = BoomerangState.Searching;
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