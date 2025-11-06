using System;
using System.Collections;
using Extensions;
using Managers;
using UnityEngine;

public class EnemyRangeBullet : MonoBehaviour, IDisableable
{
    private Transform player;
    private Vector3 direction;
    private Vector3 target;
    [SerializeField] private float speed = 4f;
    [SerializeField] private Rigidbody2D bulletRigidBody;
    
    private Coroutine deactivateCoroutine;

    public void OnEnable()
    {
        player = GameManager.Instance.Player.transform;
        target = player.transform.position;
        direction = (target - transform.position).normalized;
        transform.rotation = Quaternion.LookRotation(direction);
        bulletRigidBody.linearVelocity = transform.forward * speed;

        if (deactivateCoroutine != null) StopCoroutine(deactivateCoroutine);
        deactivateCoroutine = StartCoroutine(DeactivateBulletAfterDelay(3f));
    }

    private IEnumerator DeactivateBulletAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        SetEnabled(false);
        gameObject.ReturnObjectToPool();
    }

    public void SetEnabled(bool value)
    {
        enabled = value;
    }
}
