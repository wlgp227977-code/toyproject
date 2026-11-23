
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{
    public Enemy[] enemyPrefab;
    public EnemyData[] enemyData;
    public Transform[] spawnPoints;

    [Header("Spawn Settings")]
    public int initialEnemyCount = 3;

    private readonly List<Enemy> enemies = new List<Enemy>();
    private readonly List<Enemy> enemyPool = new List<Enemy>();

    private int wave = 1;
    private bool missionStarted = false;
    private bool waveInProgress = false;

    private void Start()
    {        
        SpawnEnemies(initialEnemyCount);
    }

    private void Update()
    {        
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("스페이스바 입력 감지!");
            StartMission();
        }
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Debug.Log("ESC 입력 감지!");
            KillAllEnemies();            
        }        
        if (missionStarted && waveInProgress && enemies.Count == 0)
        {
            waveInProgress = false;
            SpawnWave();
        }
    }
    private void KillAllEnemies()
    {
        for (int i = enemies.Count - 1; i >= 0; i--)
        {
            enemies[i].Die();
        }
    }

    private void SpawnWave()
    {
        wave++;

        int count = Mathf.RoundToInt(wave * 1.5f);       

        SpawnEnemies(count);
    }

    private void SpawnEnemies(int count)
    {        
        for (int i = 0; i < count; i++)
        {
            Debug.Log($"{i + 1}번째 적 생성");
            CreateEnemy();
        }
    }

    private void CreateEnemy()
    {
        Transform point = spawnPoints[Random.Range(0, spawnPoints.Length)];
        EnemyData data = enemyData[Random.Range(0, enemyData.Length)];

        Enemy enemy;

        if (enemyPool.Count == 0)
        {
            Enemy prefab = GetRandomEnemyPrefab();
            enemy = Instantiate(prefab, point.position, point.rotation);
            enemy.gameObject.SetActive(false);

            enemy.OnDead.AddListener(() => enemies.Remove(enemy));
            enemy.OnDead.AddListener(() => StartCoroutine(CoReturnToPoolEnemy(enemy)));
        }
        else
        {
            enemy = enemyPool[0];
            enemyPool.RemoveAt(0);
        }

        enemy.Setup(data);
        enemy.transform.position = point.position;
        enemy.transform.rotation = point.rotation;
        enemy.gameObject.SetActive(true);

        enemies.Add(enemy);
    }
    private Enemy GetRandomEnemyPrefab()
    {
        int randomValue = Random.Range(0, 100);

        if (randomValue < 60)
            return enemyPrefab[0]; // Normal
        else if (randomValue < 80)
            return enemyPrefab[1]; // Tank
        else
            return enemyPrefab[2]; // Speeder
    }

    private IEnumerator CoReturnToPoolEnemy(Enemy enemy)
    {
        yield return new WaitForSeconds(5f);

        enemy.gameObject.SetActive(false);
        enemyPool.Add(enemy);
    }

    // 미션 시작 시 외부에서 호출
    public void StartMission()
    {
         Debug.Log("미션 시작 함수 호출!");
        if (missionStarted)
            return;

        missionStarted = true;       
        
        SpawnWave();
    }

    public void OnEndGame()
    {
        missionStarted = false;

        for (int i = enemies.Count - 1; i >= 0; i--)
        {
            enemies[i].Die();
        }
    }
}
