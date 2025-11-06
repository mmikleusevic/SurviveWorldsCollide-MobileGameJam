using System.Collections;
using DefaultNamespace;
using UnityEngine;

public class MeleeEnemyAttack : MonoBehaviour, IDisableable
{
    [SerializeField] private Collider2D enemyCollider;
    [SerializeField] public float attackDamage = 10f;
    [SerializeField] private float attackSpeed = 2f;
    private float lastAttackTime;

    private Coroutine attackCoroutine;
    private PlayerHealth currentTarget;
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerHealth playerHealth = collision.GetComponent<PlayerHealth>();
        if (playerHealth)
        {
            currentTarget = playerHealth;
            if (attackCoroutine == null)
            {
                attackCoroutine = StartCoroutine(ContinuousAttack());
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.GetComponent<PlayerHealth>())
        {
            if (attackCoroutine != null)
            {
                StopCoroutine(attackCoroutine);
                attackCoroutine = null;
            }
            currentTarget = null;
        }
    }

    private IEnumerator ContinuousAttack()
    {
        while (currentTarget)
        {
            if (Time.time >= lastAttackTime + attackSpeed)
            {
                currentTarget.TakeDamage(attackDamage);
                lastAttackTime = Time.time;
            }
            yield return null;
        }
    }

    public void SetEnabled(bool value)
    {
        enabled = value;
        enemyCollider.enabled = value;
        
        if (!value && attackCoroutine != null)
        {
            StopCoroutine(attackCoroutine);
            attackCoroutine = null;
            currentTarget = null;
        }
    }
}
