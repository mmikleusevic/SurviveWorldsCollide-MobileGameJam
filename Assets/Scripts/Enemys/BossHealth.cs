using System;
using System.Collections;
using Managers;
using UnityEngine;

namespace DefaultNamespace.Enemys
{
    public class BossHealth : EnemyHealth
    {
        public override void TakeDamage(float damage)
        {
            currentHealth -= damage;
            
            hitFlash.Flash();
            
            if (currentHealth <= 0 && !isEnemyDead)
            {
                isEnemyDead = true;
                
                SoundManager.Instance.PlaySfx(deathAudio);
                
                StartCoroutine(PlayerWon());
            }
        }

        private IEnumerator PlayerWon()
        {
            IDisableable[] disablableComponents = GetComponentsInChildren<IDisableable>();
            foreach (IDisableable disablable in disablableComponents)
            {
                disablable.SetEnabled(false);
            }
            
            animator.SetTrigger("die");
            
            yield return new WaitForSeconds(1f);     
                
            gameObject.ReturnObjectToPool();
            GameManager.Instance.Win();
        }
    }
}