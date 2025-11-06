using System;
using Managers;
using System.Collections;
using DefaultNamespace;
using Extensions;
using UnityEngine;
using Random = UnityEngine.Random;

public class EnemyHealth : MonoBehaviour
{
    private const string SURVIVOR_VAMPIRE = "Survivor Vampire";

    public event Action<EnemyHealth> OnEnemyDead;
    
    [SerializeField] private float maxHealth = 100;
    protected float currentHealth;
    [SerializeField] protected HitFlash hitFlash;
    [SerializeField] private int experiencePoints = 1;
    [SerializeField] private ExperiencePickup experiencePickupPrefab;
    [SerializeField] private HealthPickup healPickupPrefab;
    [SerializeField] private SpeedBoostPickup speedPickupPrefab;
    [SerializeField] private ShieldPickup shieldPickupPrefab;
    [SerializeField] private int healPackDropChance = 5;
    [SerializeField] private int speedPackDropChance = 6;
    [SerializeField] private int shieldPackDropChance = 7;
    [SerializeField] protected bool isEnemyDead = false;
    [SerializeField] protected Animator animator;
    [SerializeField] protected AudioClip deathAudio;

    private void OnEnable()
    {
        currentHealth = maxHealth;
        
        isEnemyDead = false;
    }

    public virtual void TakeDamage(float damage)
    {
        if (isEnemyDead) return;
        
        currentHealth -= damage;
        hitFlash.Flash();

        float lifestealMultiplier = 0;
        AbilityEntry abilityEntry = GameManager.Instance.Player.AbilityTracker.GetAbility(SURVIVOR_VAMPIRE);
        
        if (abilityEntry != null)
        {
            lifestealMultiplier = abilityEntry.Data.multiplier;
        }

        float amountToHeal = damage * lifestealMultiplier;
        
        GameManager.Instance.Player.PlayerHealth.Heal(amountToHeal);

        if (currentHealth <= 0 && !isEnemyDead)
        {
            isEnemyDead = true;
            OnEnemyDead?.Invoke(this);
            StartCoroutine(EnemyDead());
        }
    }

    private IEnumerator EnemyDead()
    {
        IDisableable[] disablableComponents = GetComponentsInChildren<IDisableable>();
        foreach (IDisableable disablable in disablableComponents)
        {
            disablable.SetEnabled(false);
        }
        
        animator.SetTrigger("die");
        
        int chance = Random.Range(1, 6);
        if (chance == 1) SoundManager.Instance.PlaySfx(deathAudio);

        SpawnPickUp();
        yield return new WaitForSeconds(0.5f);
        
        gameObject.ReturnEnemyToPool();
    }

    private void SpawnPickUp()
    {
        int randomChance = Random.Range(0, 100);
        GameObject pickup;
        Vector3 spawnPosition = transform.position;
        
        if (randomChance < healPackDropChance)
        {
            pickup = healPickupPrefab.gameObject.GetObjectPooled();
        }
        else if (randomChance == speedPackDropChance)
        {
            pickup = speedPickupPrefab.gameObject.GetObjectPooled();
        }
        else if (randomChance == shieldPackDropChance)
        {
            pickup = shieldPickupPrefab.gameObject.GetObjectPooled();
        }
        else
        {
            pickup = experiencePickupPrefab.gameObject.GetObjectPooled();
            pickup.GetComponent<ExperiencePickup>().Initialize(experiencePoints);
        }
        
        if (pickup) pickup.transform.position = spawnPosition;
    }

    public void SetHealth(float multiplier)
    {
        currentHealth *= multiplier;
    }
}
