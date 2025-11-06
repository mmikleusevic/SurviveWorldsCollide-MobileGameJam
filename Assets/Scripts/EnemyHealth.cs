using Managers;
using System.Collections;
using Extensions;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100;
    private float currentHealth;
    [SerializeField] private int experiencePoints = 1;
    [SerializeField] private ExperiencePickup experiencePickupPrefab;
    [SerializeField] private HealthPickup healPickupPrefab;
    [SerializeField] private int healPackDropChance = 5;
    [SerializeField] private int xpDropChance = 50;
    [SerializeField] private bool isEnemyDead = false;
    [SerializeField] private Animator animator;
    [SerializeField] private AudioClip deathAudio;
    [SerializeField] private AudioClip enemyHitAudio;

    private bool isInvincible;

    private void OnEnable()
    {
        currentHealth = maxHealth;
        
        isEnemyDead = false;
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;

        if (currentHealth <= 0 && !isEnemyDead)
        {
            isEnemyDead = true;
            StartCoroutine(EnemyDead());
        }
    }

    private IEnumerator EnemyDead()
    {
        MeleeEnemyMovement meleeEnemyMovement = GetComponent<MeleeEnemyMovement>();
        if (meleeEnemyMovement) meleeEnemyMovement.enabled = false;

        RangeEnemyMovement rangeEnemyShooting = GetComponent<RangeEnemyMovement>();
        if (rangeEnemyShooting) rangeEnemyShooting.enabled = false;

        animator.SetTrigger("die");
        
        ///
        //TODO: Add sound effect
        ///

        SpawnPickUp();
        yield return new WaitForSeconds(0.5f);

        if(meleeEnemyMovement) meleeEnemyMovement.enabled = true;
        if(rangeEnemyShooting) rangeEnemyShooting.enabled = true;

        gameObject.ReturnToPool();
    }

    private void SpawnPickUp()
    {
        int randomChance = Random.Range(0, 100);
        if (randomChance < healPackDropChance)
        {
            Instantiate(healPickupPrefab, transform.position, Quaternion.identity);
        }
        else if(randomChance < xpDropChance && randomChance>healPackDropChance)
        {
            ExperiencePickup experiencePickup = Instantiate(experiencePickupPrefab, transform.position, Quaternion.identity);
            experiencePickup.Initialize(experiencePoints);
        }
    }
}
