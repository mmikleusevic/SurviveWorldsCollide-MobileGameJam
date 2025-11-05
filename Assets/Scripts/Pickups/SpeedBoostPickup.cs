using System;
using Player;
using UnityEngine;

public class SpeedBoostPickup : MonoBehaviour
{
    [SerializeField] private float speedBoostMultiplier;
    [SerializeField] private float duration;
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out PlayerController playerController))
        {
            playerController.SpeedBoostPickup(speedBoostMultiplier, duration);
            Destroy(gameObject);
        }
    }
}