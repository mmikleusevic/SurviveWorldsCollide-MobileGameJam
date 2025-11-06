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
    [SerializeField] private SpeedBoostPickup speedPickupPrefab;
    [SerializeField] private ShieldPickup shieldPickupPrefab;
    [SerializeField] private int healPackDropChance = 5;
    [SerializeField] private int speedPackDropChance = 6;
    [SerializeField] private int shieldPackDropChance = 7;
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
        
        SoundManager.Instance.PlaySfx(enemyHitAudio);

        if (currentHealth <= 0 && !isEnemyDead)
        {
            isEnemyDead = true;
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
        
        SoundManager.Instance.PlaySfx(deathAudio);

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
            pickup = healPickupPrefab.gameObject.GetObjectPooled();
        }
        else if (randomChance == shieldPackDropChance)
        {
            pickup = healPickupPrefab.gameObject.GetObjectPooled();
        }
        else
        {
            pickup = experiencePickupPrefab.gameObject.GetObjectPooled();
            pickup.GetComponent<ExperiencePickup>().Initialize(experiencePoints);
        }
        
        if (pickup) pickup.transform.position = spawnPosition;
    }
}
