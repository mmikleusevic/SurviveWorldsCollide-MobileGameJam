using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Extensions
{
    public class EnemyManager : MonoBehaviour
    {
        public static EnemyManager Instance { get; private set; }

        private readonly Dictionary<GameObject, Queue<GameObject>> pools = new Dictionary<GameObject, Queue<GameObject>>();
        private readonly Dictionary<GameObject, GameObject> instanceToPrefab = new Dictionary<GameObject, GameObject>();
        private readonly List<GameObject> activeEnemies = new List<GameObject>();
        private GameObject poolParent;

        private void Awake()
        {
            Instance = this;

            if (poolParent) return;
            
            poolParent = new GameObject("EnemyPool");
            poolParent.transform.SetParent(transform);
        }
        
        public void ClearAllPools()
        {
            foreach (Queue<GameObject> pool in pools.Values)
            {
                while (pool.Count > 0)
                {
                    GameObject obj = pool.Dequeue();
                    if (obj)
                    {
                        Destroy(obj);
                    }
                }
            }
            
            for (int i = activeEnemies.Count - 1; i >= 0; i--)
            {
                if (activeEnemies[i])
                {
                    Destroy(activeEnemies[i]);
                }
            }
            
            pools.Clear();
            instanceToPrefab.Clear();
            activeEnemies.Clear();
        }

        public GameObject GetPooled(GameObject enemyPrefab, Transform parent = null)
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
                enemy = Instantiate(enemyPrefab, enemyPrefab.transform.position, enemyPrefab.transform.rotation);
                instanceToPrefab[enemy] = enemyPrefab;
            }

            enemy.transform.SetParent(parent);
            activeEnemies.Add(enemy);
            return enemy;
        }

        public void ReturnToPool(GameObject enemy)
        {
            if (!instanceToPrefab.TryGetValue(enemy, out GameObject prefab))
            {
                Destroy(enemy);
                return;
            }

            activeEnemies.Remove(enemy);
            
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
        }

        public List<GameObject> GetActiveEnemies()
        {
            return new List<GameObject>(activeEnemies);
        }
    }

    public static class EnemyManagerExtensions
    {
        public static GameObject GetEnemyPooled(this GameObject prefab, Transform parent = null)
        {
            if (!EnemyManager.Instance)
            {
                Debug.LogError("EnemyManager instance not found in scene!");
                return null;
            }

            return EnemyManager.Instance.GetPooled(prefab, parent);
        }

        public static void ReturnEnemyToPool(this GameObject enemy)
        {
            if (!EnemyManager.Instance)
            {
                Debug.LogError("EnemyManager instance not found in scene!");
                return;
            }

            EnemyManager.Instance.ReturnToPool(enemy);
        }
    }
}