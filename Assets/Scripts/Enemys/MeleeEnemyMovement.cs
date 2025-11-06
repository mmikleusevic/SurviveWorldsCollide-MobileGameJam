using DefaultNamespace;
using Managers;
using UnityEngine;

public class MeleeEnemyMovement : MonoBehaviour, IDisableable
{
    [SerializeField] private Collider2D enemyCollider;
    [SerializeField] public float speed = 2f;
    [SerializeField] public float distanceFromPlayer = 0.5f;
    private Transform target;
    [SerializeField] private Animator animator;
    private Vector2 movement;
    private Vector2 lastMovement;

    private void Start()
    {
        target = GameManager.Instance?.Player?.transform;
    }

    private void Update()
    {
        UpdateSprite();
        if (!target) return;

        if (Vector3.Distance(transform.position, target.position) > distanceFromPlayer)
        {

            transform.position = Vector3.MoveTowards(transform.position, target.transform.position, speed * Time.deltaTime);
        }
    }
    
    public void SetEnabled(bool value)
    {
        enabled = value;
        enemyCollider.enabled = value;
    }

    private void UpdateSprite()
    {
        movement = (target.position - transform.position).normalized;

        if (movement.sqrMagnitude > 0.01f) lastMovement = movement;

        animator.SetFloat("moveX", lastMovement.x);
        animator.SetFloat("moveY", lastMovement.y);
        
    }
}
