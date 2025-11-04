using Managers;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100;
    private float currentHealth;
    [SerializeField] private float experiencePoints;
    [SerializeField] private ExperiencePickup experiencePickupPrefab;
    [SerializeField] private HealthPickup healPickupPrefab;
    [SerializeField] private int healPackDropChance = 5; 
    
    private bool isInvincible;
    
    private void Start()
    {
        currentHealth = maxHealth;
    }
    public void TakeDamage(float damage)
    {
        if (isInvincible)
        {
            isInvincible = false;
            GameManager.Instance.Player.RemoveShield();
            return;
        }
        
        Debug.Log("Taking Damage: " + damage);
        currentHealth -= damage;
        if (currentHealth <= 0)
        {
            if(gameObject.layer == LayerMask.NameToLayer("Player"))
            {
                Debug.Log("Player Died");
                // Handle player death (e.g., reload scene, show game over screen)
            }
            else
            {
                SpawnPickUp();
                EnemyObjectPooling.Instance.ReturnEnemyToPool(gameObject);
            }
        }
    }

    private void SpawnPickUp()
    {
        
        int randomChance = Random.Range(0, 100);
        if (randomChance < healPackDropChance)
        {
             Instantiate(healPickupPrefab, transform.position, Quaternion.identity);
        }
        else {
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
