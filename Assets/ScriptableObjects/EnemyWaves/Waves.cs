using UnityEngine;

[CreateAssetMenu(fileName = "Waves", menuName = "Scriptable Objects/Waves")]
public class Waves : ScriptableObject
{
    public Wave[] waves;

}
[System.Serializable] 
public class Wave
{
    public int waveNumber;
    public float waveTimer;
    public float spownInterval;
    public int enemyCount;

    public GameObject[] enemyType;
    public GameObject bossType;
    public AudioClip waveMusic;
}
