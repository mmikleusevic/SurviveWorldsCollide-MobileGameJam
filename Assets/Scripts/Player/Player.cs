using System;
using System.Collections;
using DefaultNamespace;
using Managers;
using UnityEngine;

namespace Player
{
    public class Player : MonoBehaviour
    {
        [field: SerializeField] public PlayerHealth PlayerHealth { get; private set; }
        [field: SerializeField] public AbilityTracker AbilityTracker { get; private set; }
        
        [field: SerializeField] public PlayerController PlayerController { get; private set; }
        private GameObject shield;
        
        private void Start()
        {
            GameManager.Instance.SetPlayer(this);
            UpgradeManager.Instance.ShowUpgradePanel();
        }

        public void AddShield(GameObject shieldPrefab)
        {
            shield = Instantiate(shieldPrefab, transform.position, transform.rotation, transform);
            PlayerHealth.GiveInvincibility();
        }

        public void RemoveShield(AudioClip clip)
        {
            SoundManager.Instance.PlaySfx(clip);
            if (!shield) return;
            Destroy(shield);
        }
    }
}