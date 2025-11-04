// using System.Collections.Generic;
// using UnityEngine;
//
// public class DamageAura : MonoBehaviour
// {
//     public float damagePerSecond = 10f;
//     public float tickRate = 1f;
//     public LayerMask enemyLayer;
//
//     private readonly Dictionary<Health, float> nextDamageTime = new Dictionary<Health, float>();
//
//     private void OnTriggerEnter(Collider other)
//     {
//         if (other.TryGetComponent(out Health enemy))
//         {
//             if (!nextDamageTime.ContainsKey(enemy)) nextDamageTime.Add(enemy, Time.time + tickRate);
//         }
//     }
//
//     private void OnTriggerExit(Collider other)
//     {
//         if (other.TryGetComponent(out Health enemy))
//         {
//             nextDamageTime.Remove(enemy);
//         }
//     }
//
//     private void Update()
//     {
//         float currentTime = Time.time;
//         
//         List<Health> enemies = new List<Health>(nextDamageTime.Keys);
//
//         foreach (Health enemy in enemies)
//         {
//             if (enemy == null)
//             {
//                 nextDamageTime.Remove(enemy);
//                 continue;
//             }
//
//             if (currentTime >= nextDamageTime[enemy])
//             {
//                 enemy.TakeDamage(damagePerSecond);
//                 nextDamageTime[enemy] = currentTime + tickRate;
//             }
//         }
//     }
// }
