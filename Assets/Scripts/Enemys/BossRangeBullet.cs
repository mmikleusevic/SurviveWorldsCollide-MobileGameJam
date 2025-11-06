using Managers;
using UnityEngine;

namespace Enemys
{
    public class BossRangeBullet : EnemyRangeBullet
    {
        [SerializeField] private float spreadRadius = 2f;
        [SerializeField] private float lifetime = 3f;

        protected override void SetBullet()
        {
            if (!GameManager.Instance?.Player) return;
            
            player = GameManager.Instance.Player.transform;
            Vector3 shootOrigin = transform.position;
            
            Vector3 targetPos = player.position + new Vector3(
                Random.Range(-spreadRadius, spreadRadius),
                Random.Range(-spreadRadius, spreadRadius),
                0f
            );
            
            Vector3 dir = (targetPos - shootOrigin).normalized;
            
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
            
            bulletRigidBody.linearVelocity = (Vector2)dir * speed;
            
            StartCoroutine(DeactivateBulletAfterDelay(lifetime));
        }
    }
}