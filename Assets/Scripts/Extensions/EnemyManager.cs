using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Extensions
{
    public static class EnemyManager
    {
        private static readonly Dictionary<GameObject, Queue<GameObject>> pools =
            new Dictionary<GameObject, Queue<GameObject>>();
        
        private static readonly Dictionary<GameObject, GameObject> instanceToPrefab =
            new Dictionary<GameObject, GameObject>();
        
        private static GameObject poolParent = new GameObject("EnemyPool");
        
        private static readonly List<GameObject> activeEnemies = new List<GameObject>();
        
        public static GameObject GetPooledEnemy(this GameObject enemyPrefab, Transform parent = null)
        {
            if (!pools.TryGetValue(enemyPrefab, out Queue<GameObject> pool))
            {
                pool = new Queue<GameObject>();
                pools[enemyPrefab] = pool;
            }

            GameObject enemy;
            if (pool.Count > 0)
            {
                enemy = pool.Dequeue();
                enemy.SetActive(true);
            }
            else
            {
                enemy = Object.Instantiate(enemyPrefab, enemyPrefab.transform.position, enemyPrefab.transform.rotation);
                instanceToPrefab[enemy] = enemyPrefab;
            }
            
            enemy.transform.SetParent(parent);
            activeEnemies.Add(enemy);

            return enemy;
        }
        
        public static void ReturnToPool(this GameObject enemy)
        {
            if (!instanceToPrefab.TryGetValue(enemy, out GameObject prefab))
            {
                Object.Destroy(enemy);
                return;
            }

            enemy.SetActive(false);
            enemy.transform.SetParent(poolParent.transform);
            enemy.transform.position = Vector3.zero;
            enemy.transform.rotation = Quaternion.identity;
            
            if (!pools.TryGetValue(prefab, out Queue<GameObject> pool))
            {
                pool = new Queue<GameObject>();
                pools[prefab] = pool;
            }

            pool.Enqueue(enemy);
            activeEnemies.Remove(enemy);
        }
        
        public static void ReturnToPool(this Component component)
        {
            component.gameObject.ReturnToPool();
        }
        
        public static void ReturnAllToPool(this Transform parent, params Transform[] exceptions)
        {
            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                Transform child = parent.GetChild(i);
                if (exceptions != null && Array.IndexOf(exceptions, child) >= 0) continue;

                child.gameObject.ReturnToPool();
            }
        }
        
        public static void ReturnAllEnemiesToPool()
        {
            foreach (GameObject enemy in activeEnemies)
            {
                enemy.ReturnToPool();
            }

            activeEnemies.Clear();
        }
        
        public static List<GameObject> GetActiveEnemies()
        {
            return new List<GameObject>(activeEnemies);
        }
    }
}