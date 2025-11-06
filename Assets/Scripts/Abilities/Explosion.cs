using System;
using System.Collections;
using Managers;
using Unity.VisualScripting;
using UnityEngine;

namespace Player
{
    public class Explosion : MonoBehaviour
    {
        private float damage;
        [SerializeField] private AudioClip sound;

        private void OnEnable()
        {
            StartCoroutine(Explode());
        }

        private IEnumerator Explode()
        {
            float duration = 0.5f;
            SoundManager.Instance.PlaySfx(sound);
            
            yield return new WaitForSeconds(duration);
            
            gameObject.ReturnObjectToPool();
        }

        public void Initialize(float damage)
        {
            this.damage = damage;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent(out EnemyHealth enemyHealth))
            {
                enemyHealth.TakeDamage(damage);
            }
        }
    }
}