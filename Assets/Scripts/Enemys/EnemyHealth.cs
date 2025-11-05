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

        gameObject.ReturnToPool();
    }

    private void SpawnPickUp()
    {
        int randomChance = Random.Range(0, 100);
        if (randomChance < healPackDropChance)
        {
            Instantiate(healPickupPrefab, transform.position, Quaternion.identity);
        }
        else
        {
            ExperiencePickup experiencePickup = Instantiate(experiencePickupPrefab, transform.position, Quaternion.identity);
            experiencePickup.Initialize(experiencePoints);
        }
    }
}
