using Managers;
using System.Collections;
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

    private bool isInvincible;

    private void OnEnable()
    {
        currentHealth = maxHealth;
        Debug.Log("Health initialized: " + currentHealth);
        isEnemyDead = false;
    }

    public void TakeDamage(float damage)
    {
        if (gameObject.layer == LayerMask.NameToLayer("Player") && isInvincible)
        {
            isInvincible = false;
            GameManager.Instance.Player.RemoveShield();
            return;
        }

        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            if (gameObject.layer == LayerMask.NameToLayer("Player"))
            {
                Debug.Log("Player Died");
                // Handle player death (e.g., reload scene, show game over screen)
            }
            else if (gameObject.layer == LayerMask.NameToLayer("Enemy"))
            {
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
        if (meleeEnemyMovement != null)
        {
            meleeEnemyMovement.enabled = false;
        }

        RangeEnemyMovement rangeEnemyShooting = GetComponent<RangeEnemyMovement>();
        if (rangeEnemyShooting != null)
        {
            rangeEnemyShooting.enabled = false;
        }


        animator.SetTrigger("die");
        SpawnPickUp();
        yield return new WaitForSeconds(0.5f);

        EnemyObjectPooling.Instance.ReturnEnemyToPool(gameObject); 

       

        if (meleeEnemyMovement != null)
        {
            meleeEnemyMovement.enabled = true;
        }
        else
        {
            rangeEnemyShooting.enabled = true;
        }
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
