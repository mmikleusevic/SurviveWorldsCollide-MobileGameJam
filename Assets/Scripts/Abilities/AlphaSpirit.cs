using System;
using System.Collections.Generic;
using Extensions;
using Managers;
using UnityEngine;

namespace Player
{
    public class AlphaSpirit : Ability
    {
        public override string AbilityName { get; protected set; }
        public override int Level { get; protected set; }

        [SerializeField] private SwipeAttack swipePrefab;
        
        private AudioClip sound;
        private float nextSwipeTime;
        private float cooldown;
        private float damage;
        private float range;
        
        public override void Initialize(UpgradeData upgradeData)
        {
            sound = upgradeData.sound;
            cooldown =  upgradeData.cooldown;
            damage = upgradeData.damage;
            range = upgradeData.range;
        }

        private void Update()
        {
            if (Time.time >= nextSwipeTime)
            {
                CheckForEnemies();
            }
        }
        
        private void CheckForEnemies()
        {
            List<GameObject> enemies = EnemyManager.Instance.GetActiveEnemies();
            Vector3 playerPosition = GameManager.Instance.Player.transform.position;

            foreach (GameObject enemy in enemies)
            {
                if (!enemy) continue;

                float distance = Vector3.Distance(enemy.transform.position, playerPosition);
                if (distance <= range)
                {
                    SoundManager.Instance.PlaySfx(sound);
                    PerformSwipe(enemy.transform.position);
                    nextSwipeTime = Time.time + cooldown;
                    break;
                }
            }
        }
        
        private void PerformSwipe(Vector3 targetPosition)
        {
            Vector3 direction = (targetPosition - transform.position).normalized;
            Quaternion rotation = Quaternion.LookRotation(Vector3.forward, direction);

            GameObject swipeObject = swipePrefab.gameObject.GetObjectPooled();
            swipeObject.transform.SetPositionAndRotation(targetPosition, rotation);
            swipeObject.GetComponent<SwipeAttack>().Initialize(damage);
        }

        public override void Destroy()
        {
            Destroy(gameObject);
        }
    }
}