using System;
using UnityEngine;

namespace Player
{
    public class GrenadeProjectile : MonoBehaviour
    {
        [SerializeField] private float height = 2f;
        [SerializeField] private GameObject explosionPrefab;
        [SerializeField] private float travelTime;
        
        private Vector3 startPos;
        private Vector3 targetPos;
        private float startTime;
        private bool initialized;
        private float damage;
        
        public void Initialize(Vector3 target, float damage)
        {
            startPos = transform.position;
            targetPos = target;
            startTime = Time.time;
            initialized = true;
            this.damage = damage;
        }

        private void Update()
        {
            if (!initialized) return;

            float t = (Time.time - startTime) / travelTime;
            t = Mathf.Clamp01(t);
            
            Vector3 position = Vector3.Lerp(startPos, targetPos, t);
            
            float arc = height * 4 * (t - t * t);
            position.y += arc;

            transform.position = position;

            if (t >= 1f)
            {
                initialized = false;
                Explode();
            }
        }
        
        private void Explode()
        {
            if (!explosionPrefab) return; 
                
            GameObject explosionObject = explosionPrefab.GetObjectPooled();
            explosionObject.GetComponent<Explosion>().Initialize(damage);
            explosionObject.transform.position = transform.position;
 
            gameObject.ReturnObjectToPool();
        }
    }
}