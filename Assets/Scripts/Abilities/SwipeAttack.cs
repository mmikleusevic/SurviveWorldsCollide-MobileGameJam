using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Player
{
    public class SwipeAttack : MonoBehaviour
    {
        [SerializeField] private float lifetime = 0.3f;
        
        private float damage;
        private bool hasHit;

        public void Initialize(float damage)
        {
            this.damage = damage;
            StartCoroutine(LifetimeRoutine());
            hasHit = false;
        }

        private IEnumerator LifetimeRoutine()
        {
            yield return new WaitForSeconds(lifetime);
            gameObject.ReturnObjectToPool();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent(out EnemyHealth enemyHealth) && !hasHit)
            {
                hasHit = true;
                enemyHealth.TakeDamage(damage);
            }
        }
    }
}