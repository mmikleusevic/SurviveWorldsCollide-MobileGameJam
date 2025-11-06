using UnityEngine;
using System.Collections;

public class BossRangeAbilityBullet : MonoBehaviour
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
        // Calculate direction towards the player with random offset
        target += new Vector3(Random.Range(-2f, 2f), Random.Range(-2f, 2f), 0);
        direction = (target - transform.position).normalized;
        transform.rotation = Quaternion.LookRotation(direction);
        bulletRigidBody.linearVelocity = transform.forward * speed;
        StartCoroutine(DeactivateBulletAfterDelay(3f));
    }

    private IEnumerator DeactivateBulletAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        gameObject.GetComponent<BossRangeAbilityBullet>().enabled = false;
        gameObject.SetActive(false);

    }
}
