using DefaultNamespace;
using UnityEngine;

public class MeleeEnemyAttack : MonoBehaviour, IDisableable
{
    [SerializeField] private Collider2D enemyCollider;
    [SerializeField] public float attackDamage = 10f;
    [SerializeField] private float attackSpeed = 2f;
     private float lastAttackTime;

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (Time.time >= lastAttackTime + attackSpeed)
        {
            PlayerHealth playerHealth = collision.GetComponent<PlayerHealth>();
            if (playerHealth)
            {
                playerHealth.TakeDamage(attackDamage);
                lastAttackTime = Time.time;
            }
        }
    }

    public void SetEnabled(bool value)
    {
        enabled = value;
        enemyCollider.enabled = value;
    }
}
