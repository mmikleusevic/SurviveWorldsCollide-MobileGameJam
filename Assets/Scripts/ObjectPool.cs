using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    public static ObjectPool Instance { get; private set; }

        private readonly Dictionary<GameObject, Queue<GameObject>> pools = new Dictionary<GameObject, Queue<GameObject>>();
        private readonly Dictionary<GameObject, GameObject> instanceToPrefab = new Dictionary<GameObject, GameObject>();
        private readonly List<GameObject> activeEnemies = new List<GameObject>();
        private GameObject poolParent;

        private void Awake()
        {
            Instance = this;

            if (poolParent) return;
            
            poolParent = new GameObject("Pool");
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
        }

        public GameObject GetObjectPooled(GameObject objPrefab, Transform parent = null)
        {
            
            if (!pools.TryGetValue(objPrefab, out Queue<GameObject> pool))
            {
                pool = new Queue<GameObject>();
                pools[objPrefab] = pool;
            }

            GameObject obj;
            if (pool.Count > 0)
            {
                obj = pool.Dequeue();
                obj.SetActive(true);
            }
            else
            {
                obj = Instantiate(objPrefab, objPrefab.transform.position, objPrefab.transform.rotation);
                instanceToPrefab[obj] = objPrefab;
            }

            obj.transform.SetParent(parent);
            activeEnemies.Add(obj);
            return obj;
        }

        public void ReturnObjectToPool(GameObject obj)
        {
            if (!instanceToPrefab.TryGetValue(obj, out GameObject prefab))
            {
                Destroy(obj);
                return;
            }
            
            obj.SetActive(false);
            obj.transform.SetParent(poolParent.transform);
            obj.transform.position = Vector3.zero;
            obj.transform.rotation = Quaternion.identity;

            if (!pools.TryGetValue(prefab, out Queue<GameObject> pool))
            {
                pool = new Queue<GameObject>();
                pools[prefab] = pool;
            }

            pool.Enqueue(obj);
        }
    }

    public static class BulletPoolExtensions
    {
        public static GameObject GetObjectPooled(this GameObject prefab, Transform parent = null)
        {
            if (!ObjectPool.Instance)
            {
                Debug.LogError("ObjectPool instance not found in scene!");
                return null;
            }

            return ObjectPool.Instance.GetObjectPooled(prefab, parent);
        }

        public static void ReturnObjectToPool(this GameObject obj)
        {
            if (!ObjectPool.Instance)
            {
                Debug.LogError("ObjectPool instance not found in scene!");
                return;
            }

            ObjectPool.Instance.ReturnObjectToPool(obj);
        }
    }