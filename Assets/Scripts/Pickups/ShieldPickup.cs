using System;
using Managers;
using UnityEngine;

public class ShieldPickup : MonoBehaviour
{
    [SerializeField] private GameObject shieldPrefab;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out Player.Player player))
        {
            player.AddShield(shieldPrefab);
            Destroy(gameObject);
        }
    }
}