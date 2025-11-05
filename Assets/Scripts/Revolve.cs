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
        Debug.Log("onTriggerEnter");
        if (other.TryGetComponent(out Health health))
        {
            health.TakeDamage(rotatingAbility.Damage);
        }
    }
}