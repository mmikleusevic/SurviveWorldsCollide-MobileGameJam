using System;
using System.Collections;
using Managers;
using Player;
using UnityEngine;

namespace DefaultNamespace
{
    public class PlayerHealth : MonoBehaviour
    {
        public event Action<float, float> OnHealthChanged; 
        
        [SerializeField] private Animator animator;
        [SerializeField] private AudioClip shieldBreakSound;
        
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
                //TODO: Najvjv ces tu stavit shield hit sound effect
                isInvincible = false;
                GameManager.Instance.Player.RemoveShield(shieldBreakSound);
                return;
            }
                
            //TODO: Dodaj enemyHitAudio effekt

            currentHealth -= damage;
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
            
            if (currentHealth <= 0)
            {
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
        }
    }
}