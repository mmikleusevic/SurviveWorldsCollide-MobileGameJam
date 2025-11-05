using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class EnemyObjectPooling : MonoBehaviour
{
    public static EnemyObjectPooling Instance { get; private set; }
    
    /// <summary>
    /// Melee Enemys Pool
    /// </summary>
    List<GameObject> pulledTankerEnemys = new();
    List<GameObject> allPulledTankerEnemys = new();
    [SerializeField] private GameObject tankerEnemy;
    private int tankerEnemyPoolSize;
    
    /// <summary>
    /// Range Enemys Pool
    /// </summary>
    List<GameObject> pulledBarrellEnemys = new();
    List<GameObject> allPulledBarrelEnemys = new();
    [SerializeField] private GameObject barrelEnemy;
    private int barrelEnemyPoolSize;

    /// <summary>
    /// Range Enemys Pool
    /// </summary>
    List<GameObject> pulledRobotEnemys = new();
    List<GameObject> allPulledRobotEnemys = new();
    [SerializeField] private GameObject robotEnemy;
    private int aEnemyPoolSize;

    /// <summary>
    /// Range Enemys Pool
    /// </summary>
    List<GameObject> pulledBirdEnemys = new();
    List<GameObject> allPulledBirdEnemys = new();
    [SerializeField] private GameObject birdEnemy;
    private int birdEnemyPoolSize;

    [SerializeField] private Transform playerPrefab;
    [SerializeField] List<GameObject> allPulledEnemys = new();


    private void Awake()
    {
        Instance = this;
    }

    public void InitializeEnemysPool(GameObject enemyType, int poolSize)
    {
        
        if (enemyType == tankerEnemy)
        {
            for (int i = allPulledTankerEnemys.Count; i < poolSize; i++)
            {
                GameObject enemy = Instantiate(enemyType);
                enemy.SetActive(false);
                pulledTankerEnemys.Add(enemy);
                allPulledTankerEnemys.Add(enemy);
            }
        }
        else if (enemyType == barrelEnemy)
        {
            for (int i = allPulledBarrelEnemys.Count; i < poolSize; i++)
            {
                GameObject enemy = Instantiate(enemyType);
                enemy.SetActive(false);
                pulledBarrellEnemys.Add(enemy);
                allPulledBarrelEnemys.Add(enemy);
            }
        }
        /////
        else if (enemyType == robotEnemy)
        {
            for (int i = allPulledRobotEnemys.Count; i < poolSize; i++)
            {
                GameObject enemy = Instantiate(enemyType);
                enemy.SetActive(false);
                pulledRobotEnemys.Add(enemy);
                allPulledRobotEnemys.Add(enemy);
            }
        }
        else if (enemyType == birdEnemy)
        {
            for (int i = allPulledBirdEnemys.Count; i < poolSize; i++)
            {
                GameObject enemy = Instantiate(enemyType);
                enemy.SetActive(false);
                pulledBirdEnemys.Add(enemy);
                allPulledBirdEnemys.Add(enemy);
            }
        }
    }

    public void ActivateEnemy(GameObject enemyType)
    {
        
        if (enemyType == tankerEnemy)
        {
            for (int i = 0; i < pulledTankerEnemys.Count; i++)
            {
                if (!pulledTankerEnemys[i].activeInHierarchy)
                {
                    pulledTankerEnemys[i].transform.position = SetEnemyPosition();
                    pulledTankerEnemys[i].SetActive(true);
                    allPulledEnemys.Add(enemyType);
                    return;
                }

            }
            InitializeEnemysPool(tankerEnemy, pulledTankerEnemys.Count+1);
            pulledTankerEnemys[pulledTankerEnemys.Count - 1].transform.position = SetEnemyPosition();
            pulledTankerEnemys[pulledTankerEnemys.Count - 1].SetActive(true);
            allPulledEnemys.Add(enemyType);

        }
        else if (enemyType == barrelEnemy)
        {
            for (int i = 0; i < pulledBarrellEnemys.Count; i++)
            {
                if (!pulledBarrellEnemys[i].activeInHierarchy)
                {
                    pulledBarrellEnemys[i].transform.position = SetEnemyPosition();
                    pulledBarrellEnemys[i].SetActive(true);
                    allPulledEnemys.Add(enemyType);
                    return;
                }
            }
            InitializeEnemysPool(barrelEnemy, pulledBarrellEnemys.Count+1);
            pulledBarrellEnemys[pulledBarrellEnemys.Count - 1].transform.position = SetEnemyPosition();
            pulledBarrellEnemys[pulledBarrellEnemys.Count - 1].SetActive(true);
            allPulledEnemys.Add(enemyType);
        }
        else if (enemyType == robotEnemy)
        {
            for (int i = 0; i < pulledRobotEnemys.Count; i++)
            {
                if (!pulledRobotEnemys[i].activeInHierarchy)
                {
                    pulledRobotEnemys[i].transform.position = SetEnemyPosition();
                    pulledRobotEnemys[i].SetActive(true);
                    allPulledEnemys.Add(enemyType);
                    return;
                }
            }
            InitializeEnemysPool(robotEnemy, pulledRobotEnemys.Count+1);
            pulledRobotEnemys[pulledRobotEnemys.Count - 1].transform.position = SetEnemyPosition();
            pulledRobotEnemys[pulledRobotEnemys.Count - 1].SetActive(true);
            allPulledEnemys.Add(enemyType);
        }
        else if (enemyType == birdEnemy)
        {
            for (int i = 0; i < pulledBirdEnemys.Count; i++)
            {
                if (!pulledBirdEnemys[i].activeInHierarchy)
                {
                    pulledBirdEnemys[i].transform.position = SetEnemyPosition();
                    pulledBirdEnemys[i].SetActive(true);
                    allPulledEnemys.Add(enemyType);
                    return;
                }
            }
            InitializeEnemysPool(birdEnemy, pulledBirdEnemys.Count+1);
            pulledBirdEnemys[pulledBirdEnemys.Count - 1].transform.position = SetEnemyPosition();
            pulledBirdEnemys[pulledBirdEnemys.Count - 1].SetActive(true);
            allPulledEnemys.Add(enemyType);
        }
    }

    private Vector3 SetEnemyPosition()
    {
        Vector3 playerPosition = playerPrefab.position;
        float spawnRadius = Random.Range(10, 20);
        float spownPoint = Random.Range(0, 360);
        float spawnX = playerPosition.x + spawnRadius * Mathf.Cos(spownPoint * Mathf.Deg2Rad);
        float spawnY = playerPosition.y + spawnRadius * Mathf.Sin(spownPoint * Mathf.Deg2Rad);
        return new Vector3(spawnX, spawnY, 0);
    }

    public void ReturnEnemyToPool(GameObject enemy)
    {
        
        enemy.SetActive(false);
        allPulledEnemys.Remove(enemy);
    }

}
