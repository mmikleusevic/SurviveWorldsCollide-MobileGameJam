using UnityEngine;

[CreateAssetMenu(fileName = "EnemysInAWave", menuName = "Scriptable Objects/EnemysInAWave")]
public class EnemysInAWave : ScriptableObject
{
    
    public EnemyInWave[] enemysInAWave;
}
[System.Serializable]
public class EnemyInWave
{
    public GameObject enemyPrefab;
    public int enemyCount;
    public float spawnInterval;
    public int enemyMaxHp;
    public int enemyXp;
    public int enemyDamage;
}
