using System;
using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    [SerializeField] private float healAmount;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out Health health))
        {
            Debug.Log("Health entered: " + health.name);
            health.Heal(healAmount);
            Destroy(gameObject);
        }
    }
}
