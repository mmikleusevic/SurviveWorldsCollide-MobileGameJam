using System;
using Managers;
using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    [SerializeField] private float healAmount;
    [SerializeField] private AudioClip healthSound;
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out Health health))
        {
            SoundManager.Instance.PlaySfx(healthSound);
            health.Heal(healAmount);
            Destroy(gameObject);
        }
    }
}
