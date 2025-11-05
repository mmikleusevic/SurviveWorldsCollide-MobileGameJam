using System;
using System.Linq;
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
    
    private Vector2 startPosition;
    private BoomerangState boomerangState;
    private float damage;
    private float range;
    private float speed;
    private bool returning;
    
    private void Start()
    {
        startPosition = transform.position;
        player = GameManager.Instance.Player;
    }
    
    public override void Initialize(UpgradeData upgradeData)
    {
        damage = upgradeData.damage;
        range = upgradeData.range;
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
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        if (enemies.Length == 0)
            return;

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
        if (dist < 0.1f)
        {
            Health enemy = currentTarget.GetComponent<Health>();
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
        if (dist < 0.1f)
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