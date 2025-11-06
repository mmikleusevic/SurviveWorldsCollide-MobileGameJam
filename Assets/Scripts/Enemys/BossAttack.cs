using System.Collections;
using Extensions;
using Managers;
using UnityEngine;

namespace DefaultNamespace.Enemys
{
    public class BossAttack : MonoBehaviour
    {
        [SerializeField] private EnemyRangeBullet BossBulletMidPrefab;
        [SerializeField] private EnemyRangeBullet BossBulletSmallPrefab;
        [SerializeField] private EnemyRangeBullet BossBulletBigPrefab;
        
        [SerializeField] private float cooldown = 2f;
        [SerializeField] private int burstCount = 5;
        [SerializeField] private float burstInterval = 0.15f;
        [SerializeField] private int shotgunPellets = 8;
        [SerializeField] public float shootDistanceFromPlayer = 10f;
        
        private Transform target;

        private void Start()
        {
            StartCoroutine(Shoot());
        }
        
        private IEnumerator Shoot()
        {
            target = GameManager.Instance?.Player?.transform;

            while (true)
            {
                if (target && Vector3.Distance(transform.position, target.position) < shootDistanceFromPlayer)
                {
                    StartCoroutine(Attack());
                }

                yield return new WaitForSeconds(cooldown);
            }
        }

        private IEnumerator Attack()
        {
            int random = Random.Range(0, 3);
            
            if (random == 0)
            {
                StartCoroutine(AttackShotgun());
            }
            else if (random == 1)
            {
                StartCoroutine(AttackBurst());
            }
            else
            {
                AttackSingle();
            }

            yield return null;
        }

        private IEnumerator AttackShotgun()
        {
            for (int i = 0; i < shotgunPellets; i++)
            {
                FireBullet(BossBulletSmallPrefab);
            }

            yield return new WaitForSeconds(2f);
        }

        private IEnumerator AttackBurst()
        {
            for (int i = 0; i < burstCount; i++)
            {
                FireBullet(BossBulletMidPrefab);
                yield return new WaitForSeconds(burstInterval);
            }
        }

        private void AttackSingle()
        {
            FireBullet(BossBulletBigPrefab);
        }

        private void FireBullet(EnemyRangeBullet bulletPrefab)
        {
            GameObject bulletObj = bulletPrefab.gameObject.GetObjectPooled();
            bulletObj.transform.position = transform.position;
            bulletObj.transform.rotation = Quaternion.identity;
            bulletObj.GetComponent<EnemyRangeBullet>().enabled = true;
        }
    }
}