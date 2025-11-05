using System;
using Managers;
using System.Collections;
using UnityEngine;

public class RangeEnemyAttack : MonoBehaviour, IDisableable
{
    [SerializeField] private GameObject bullet;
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

    private IEnumerator Shoot() {
        
        target = GameManager.Instance?.Player?.transform;

        if (Vector3.Distance(transform.position, target.position) < shootDistanceFromPlayer)
        {
            bullet.SetActive(true);
            bullet.transform.GetChild(0).gameObject.SetActive(true);
        }
        yield return new WaitForSeconds(reloadTime);
        yield return Shoot();
    }
}
