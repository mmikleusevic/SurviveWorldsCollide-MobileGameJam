using DefaultNamespace;
using Extensions;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float damage = 10;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.TryGetComponent(out PlayerHealth health))
        {
            health.TakeDamage(damage);
            gameObject.ReturnObjectToPool();
        }
    }
}
