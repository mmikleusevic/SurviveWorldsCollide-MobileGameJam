using System;
using System.Collections;
using Extensions;
using Managers;
using UnityEngine;

public class EnemyRangeBullet : MonoBehaviour, IDisableable
{
    protected Transform player;
    protected Vector3 direction;
    protected Vector3 target;
    [SerializeField] protected float speed = 4f;
    [SerializeField] protected Rigidbody2D bulletRigidBody;
    
    private Coroutine deactivateCoroutine;

    public void OnEnable()
    {
        SetBullet();
    }

    protected virtual void SetBullet()
    {
        player = GameManager.Instance.Player.transform;
        target = player.transform.position;
        direction = (target - transform.position).normalized;
        transform.rotation = Quaternion.LookRotation(direction);
        bulletRigidBody.linearVelocity = transform.forward * speed;

        if (deactivateCoroutine != null) StopCoroutine(deactivateCoroutine);
        deactivateCoroutine = StartCoroutine(DeactivateBulletAfterDelay(3f));
    }

    protected IEnumerator DeactivateBulletAfterDelay(float delay)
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
