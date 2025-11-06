using System;
using System.Collections;
using Managers;
using Player;
using UnityEngine;
using Random = UnityEngine.Random;

namespace DefaultNamespace
{
    public class PlayerHealth : MonoBehaviour
    {
        public event Action<float, float> OnHealthChanged; 
        
        [SerializeField] private Animator animator;
        [SerializeField] private AudioClip shieldBreakSound;
        [SerializeField] private AudioClip[] playerHitSounds;
        [SerializeField] private AudioClip playerDeadSound;
        [SerializeField] private float maxHealth = 100;
        
        private float currentHealth;

        private bool isInvincible;

        private void OnEnable()
        {
            currentHealth = maxHealth;
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }

        public void TakeDamage(float damage)
        {
            
            
            if (isInvincible)
            {
                isInvincible = false;
                GameManager.Instance.Player.RemoveShield(shieldBreakSound);
                return;
            }

            int index = Random.Range(0, playerHitSounds.Length);
            AudioClip clip = playerHitSounds[index];
            
            SoundManager.Instance.PlaySfx(clip);

            currentHealth -= damage;
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
            
            if (currentHealth <= 0)
            {
                SoundManager.Instance.PlaySfx(playerDeadSound);
                GameManager.Instance.Lose();
            }
        }
        
        public void GiveInvincibility()
        {
            isInvincible = true;
        }

        public void Heal(float healAmount)
        {
            currentHealth = Mathf.Clamp(currentHealth + healAmount, 0, maxHealth);
            
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }

        public void MultiplyMaxHP(float multiplier)
        {
            maxHealth *= multiplier;
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }
    }
}