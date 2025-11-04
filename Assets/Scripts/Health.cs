using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100;
    private float currentHealth;
    [SerializeField] private float experiencePoints;

    [SerializeField] private GameObject experiencePointPrefab;
    [SerializeField] private GameObject healPackPrefab;
    [SerializeField] private int healPackDropChance = 5; 

    private void Start()
    {
        currentHealth = maxHealth;
    }
    public void TakeDamage(float damage)
    {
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
                SpownPickUp();
                EnemyObjectPooling.Instance.ReturnEnemyToPool(gameObject);
            }
        }
    }

    private void SpownPickUp()
    {
        
        int randomChance = Random.Range(0, 100);
        if (randomChance < healPackDropChance)
        {
            Instantiate(healPackPrefab, transform.position, Quaternion.identity);
        }
        else {
            Instantiate(experiencePointPrefab, transform.position, Quaternion.identity);
        }
    }

}
