using UnityEngine;

public class MeleeEnemyAttack : MonoBehaviour
{
    [SerializeField] public float attackDamage = 10f;
    [SerializeField] private float attackSpeed = 2f;
     private float lastAttackTime;

    private void OnTriggerStay2D(Collider2D collision)
    {
        
            if (Time.time >= lastAttackTime + attackSpeed)
            {
                Health playerHealth = collision.GetComponent<Health>();
                if (playerHealth != null)
                {
                    playerHealth.TakeDamage(attackDamage);
                    lastAttackTime = Time.time;
                }
            }
        
    }
}
