using System;
using Managers;
using UnityEngine;

public class ShieldPickup : MonoBehaviour
{
    [SerializeField] private GameObject shieldPrefab;
    [SerializeField] private AudioClip shieldSound;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out Player.Player player))
        {
            player.AddShield(shieldPrefab);
            SoundManager.Instance.PlaySfx(shieldSound);
            gameObject.ReturnObjectToPool();
        }
    }
}