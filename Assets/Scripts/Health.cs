using Managers;
using System.Collections;
using Extensions;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100;
    private float currentHealth;
    [SerializeField] private float experiencePoints = 1;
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
        if (gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            if (isInvincible) {
                ///
                //TODO: Najvjv ces tu stavit shield hit sound effect
                ///
                isInvincible = false;
                GameManager.Instance.Player.RemoveShield();
                return;
            }
            ///
            //TODO: Dodaj enemyHitAudio effekt
            ///
        }

        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            if (gameObject.layer == LayerMask.NameToLayer("Player"))
            {
                
                // Handle player death (e.g., reload scene, show game over screen)
            }
            else if (gameObject.layer == LayerMask.NameToLayer("Enemy"))
            {
                Debug.Log("Enemy Health Depleted");
                if (!isEnemyDead)
                {
                    isEnemyDead = true;
                    StartCoroutine(EnemyDead());
                }

            }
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
        else
        {
            ExperiencePickup experiencePickup = Instantiate(experiencePickupPrefab, transform.position, Quaternion.identity);
            experiencePickup.Initialize(experiencePoints);
        }
    }

    public void GiveInvincibility()
    {
        isInvincible = true;
    }

    public void Heal(float healAmount)
    {
        currentHealth = Mathf.Clamp(currentHealth + healAmount, 0, maxHealth);
    }
}
