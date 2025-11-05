using Managers;
using UnityEngine;

public class RangeEnemyMovement : MonoBehaviour
{
    [SerializeField] public float speed = 2f;
    [SerializeField] public float distanceFromPlayer = 5f;
    private Transform target;


    private void Start()
    {
        target = GameManager.Instance?.Player?.transform;
    }

    private void Update()
    {
        if(!target) return;

        if (Vector3.Distance(transform.position, target.position) > distanceFromPlayer) {

            transform.position = Vector3.MoveTowards(transform.position, target.transform.position, speed * Time.deltaTime);
        }
    }
}
