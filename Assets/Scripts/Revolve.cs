using System;
using UnityEngine;

public class Revolve : MonoBehaviour
{
    [SerializeField] private RotatingAbility rotatingAbility;
    
    private void Update()
    {
        gameObject.transform.Rotate(0, 0, rotatingAbility.RotationSpeed / 3 * Time.deltaTime);    
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out EnemyHealth health))
        {
            health.TakeDamage(rotatingAbility.Damage);
        }
    }
}