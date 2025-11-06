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

        [SerializeField] private UpgradeData alphaSpirit;
        
        private void Start()
        {
            Ability newAbility = Instantiate(alphaSpirit.prefab, transform);
            newAbility.Initialize(alphaSpirit);
            AbilityTracker.AddAbility(alphaSpirit, newAbility.gameObject);
            
            GameManager.Instance.StartGame(this);
        }

        public void AddShield(GameObject shieldPrefab)
        {
            if (shield) return;
            
            shield = shieldPrefab.GetObjectPooled(transform);
            shield.transform.position = transform.position;
            shield.transform.rotation = transform.rotation;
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