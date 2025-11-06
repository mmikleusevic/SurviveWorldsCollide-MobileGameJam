using Extensions;
using Managers;
using System.Collections;
using TMPro;
using UnityEngine;

public class SpawningEnemyWaves : MonoBehaviour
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
        
        timeBetweenWaves = enemyWavesData.waves[waveIndex].waveTimer;
    }

    private void Update()
    {
        if (!UpgradeManager.HasSelectedFirstUpgrade)
        {
            waveTimerText.text = "Select your first upgrade!";
            return;
        }
        
        if(timeBetweenWaves > 0)
        {
            if (startNextWave) {
                SpawnEnemies();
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

    private void SpawnEnemies() {
        startNextWave = false;
        

        StartCoroutine(OneByOneSpown());
        
    }

    private IEnumerator OneByOneSpown() {
        Wave wave = enemyWavesData.waves[waveIndex];

        SoundManager.Instance.PlayMusic(wave.waveMusic);
        
        if(wave.bossType != null)
        {
            GameObject boss = wave.bossType.GetPooledEnemy();
            boss.transform.position = GetEnemyPosition();
            yield return new WaitForSeconds(wave.spownInterval);
        }

        for (int i = 0; i < wave.enemyCount; i++)
        {
            int index = Random.Range(0, wave.enemyType.Length);
            GameObject enemyPrefab = wave.enemyType[index];

            GameObject enemy = enemyPrefab.GetEnemyPooled();
            
            enemy.transform.position = GetEnemyPosition();
            
            IDisableable[] disablableComponents = enemy.GetComponentsInChildren<IDisableable>();
            foreach (IDisableable disablable in disablableComponents)
            {
                disablable.SetEnabled(true);
            }
            
            yield return new WaitForSeconds(wave.spownInterval);
        }

    }

    private Vector3 GetEnemyPosition()
    {
        Player.Player player = GameManager.Instance.Player;

        if (!player) return Vector3.zero;
        
        Vector3 playerPosition = player.transform.position;
        float spawnRadius = Random.Range(7, 10);
        float spownPoint = Random.Range(0, 360);
        float spawnX = playerPosition.x + spawnRadius * Mathf.Cos(spownPoint * Mathf.Deg2Rad);
        float spawnY = playerPosition.y + spawnRadius * Mathf.Sin(spownPoint * Mathf.Deg2Rad);
        return new Vector3(spawnX, spawnY, 0);
    }
}
