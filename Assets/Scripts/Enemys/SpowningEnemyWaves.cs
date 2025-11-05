using TMPro;
using UnityEngine;

public class SpowningEnemyWaves : MonoBehaviour
{
    [SerializeField] private Waves enemyWavesData;
    private float timeBetweenWaves;
    private int waveIndex = 0;
    private bool startNextWave = true;

    [SerializeField] private GameObject barrelEnemyPrefab;
    [SerializeField] private GameObject robotEnemyPrefab;
    [SerializeField] private GameObject tankerEnemy;
    [SerializeField] private GameObject birdEnemy;
    [SerializeField] private TMP_Text waveTimerText;

    private void Start()
    {
        if(enemyWavesData.waves.Length == 0) 
        {
            Debug.LogError("No waves data found!");
            return;
        }
        else
        {
            timeBetweenWaves = enemyWavesData.waves[waveIndex].waveTimer;
            Debug.Log(timeBetweenWaves);

        }

    }

    private void FixedUpdate()
    {

        if(timeBetweenWaves > 0)
        {
            if (startNextWave) {
                InitializeNextWave();
            }

            if (timeBetweenWaves < 10)
            {
                waveTimerText.text = "Next Wave In: " + Mathf.CeilToInt(timeBetweenWaves).ToString();

            }
            else {
                waveTimerText.text = "Incoming wave!";
            }
            timeBetweenWaves -= Time.deltaTime;
        }
        else {             
            waveIndex++;
            if(waveIndex < enemyWavesData.waves.Length)
            {
                timeBetweenWaves = enemyWavesData.waves[waveIndex].waveTimer;
                
                startNextWave = true;
            }
            else
            {
                waveTimerText.text = "FINAL WAVE";
            }
        }

    }

    private void InitializeNextWave() {
        startNextWave = false;

        for(int i = 0; i < enemyWavesData.waves[waveIndex].enemyType.Length; i++) 
        {
            InitializeAllEnemysInWave(enemyWavesData.waves[waveIndex].enemyType[i]);
            ActivateAllEnemysInWave(enemyWavesData.waves[waveIndex].enemyType[i]);
        }
    }

    private void InitializeAllEnemysInWave(GameObject enemyPrefab) 
    {
        EnemyObjectPooling.Instance.InitializeEnemysPool(enemyPrefab, enemyWavesData.waves[waveIndex].enemyCount);
    }

    private void ActivateAllEnemysInWave(GameObject enemyPrefab) 
    {
        for (int i = 0; i < enemyWavesData.waves[waveIndex].enemyCount; i++)
        {
            EnemyObjectPooling.Instance.ActivateEnemy(enemyPrefab);
        }
    }

}
