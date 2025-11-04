using UnityEngine;

public class MeleeEnemyMovement : MonoBehaviour
{
    [SerializeField] public float speed = 2f;
    [SerializeField] public float distanceFromPlayer = 0.5f;
    [SerializeField] private Transform target;


    private void Start()
    {
        GameObject targetObject = GameObject.FindGameObjectWithTag("Player");
        if (targetObject) target = targetObject.transform;
    }

    private void Update()
    {
        if (!target) return;

        if (Vector3.Distance(transform.position, target.position) > distanceFromPlayer)
        {

            transform.position = Vector3.MoveTowards(transform.position, target.transform.position, speed * Time.deltaTime);
        }
    }
}
