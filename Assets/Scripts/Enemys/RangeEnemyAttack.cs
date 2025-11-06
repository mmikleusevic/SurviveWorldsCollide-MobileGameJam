using System;
using Managers;
using System.Collections;
using Extensions;
using UnityEngine;

public class RangeEnemyAttack : MonoBehaviour, IDisableable
{
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] public float shootDistanceFromPlayer = 10f;
    private Transform target;
    [SerializeField] private float reloadTime= 4f;

    private void OnEnable()
    {
        StartCoroutine(Shoot());
    }
    
    public void SetEnabled(bool value)
    {
        enabled = value;
    }

    private IEnumerator Shoot()
    {
        target = GameManager.Instance?.Player?.transform;

        while (true)
        {
            if (target && Vector3.Distance(transform.position, target.position) < shootDistanceFromPlayer)
            {
                GameObject bulletObj = bulletPrefab.GetObjectPooled();
                bulletObj.transform.position = transform.position;
                bulletObj.GetComponent<EnemyRangeBullet>().enabled = true;
            }

            yield return new WaitForSeconds(reloadTime);
        }
    }
}
