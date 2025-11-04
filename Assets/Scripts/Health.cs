using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100;
    private float currentHealth;
    [SerializeField] private float experiencePoints;
    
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
                Debug.Log(gameObject.name + " Died");
                //player.AddXp(experiencePoints);
                //ReturnEnemysToPool(gameObject);
            }
        }
    }

}
