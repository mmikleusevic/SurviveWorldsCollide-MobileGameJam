using System.Collections;
using UnityEngine;

public class EnemyRangeBullet : MonoBehaviour
{
    private GameObject player;
    [SerializeField] private GameObject enemy;
    private Vector3 direction;
    private Vector3 target;
    [SerializeField] private float speed = 4f;
    [SerializeField] private Rigidbody2D bulletRigidBody;
    
    private void OnEnable()
    {        
        player = GameObject.FindGameObjectWithTag("Player");
        gameObject.transform.position = enemy.transform.position;
        target = player.transform.position;
        direction = (target - transform.position).normalized;
        transform.rotation = Quaternion.LookRotation(direction);
        bulletRigidBody.linearVelocity = transform.forward * speed;
        StartCoroutine(DeactivateBulletAfterDelay(3f));
    }

    private IEnumerator DeactivateBulletAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        //gameObject.GetComponent<EnemyRangeBullet>().enabled = false;
        gameObject.SetActive(false);

    }

}
