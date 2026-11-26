using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public Enemy[] enemyPrefab;
    public EnemyData[] enemyData;
    public Transform[] spawnPoints;

    [Header("Spawn Settings")]
    public int initialEnemyPerPoint = 3;     // 각 스폰포인트마다 초기 스폰 수

    private readonly List<Enemy> enemies = new List<Enemy>();
    private readonly List<Enemy> enemyPool = new List<Enemy>();

    public int AliveCount => enemies.Count;
    public event Action OnAliveChanged;      // 생성/사망 시마다 호출

    // 시작 시: 모든 스폰포인트에서 정해진 수만큼 동시 스폰
    public void SpawnInitial()
    {
        foreach (var point in spawnPoints)
            for (int i = 0; i < initialEnemyPerPoint; i++)
                CreateEnemy(point);
    }

    // 웨이브용: 랜덤 포인트에서 count마리
    public void SpawnRandom(int count)
    {
        if (spawnPoints == null || spawnPoints.Length == 0) return;

        for (int i = 0; i < count; i++)
            CreateEnemy(spawnPoints[UnityEngine.Random.Range(0, spawnPoints.Length)]);
    }

    // 미션 종료 시 GameManager가 호출
    public void KillAll()
    {
        for (int i = enemies.Count - 1; i >= 0; i--)
            enemies[i].Die();
    }

    private void CreateEnemy(Transform point)
    {
        EnemyData data = enemyData[UnityEngine.Random.Range(0, enemyData.Length)];

        Enemy enemy;

        if (enemyPool.Count == 0)
        {
            Enemy prefab = GetRandomEnemyPrefab();
            enemy = Instantiate(prefab, point.position, point.rotation);
            enemy.gameObject.SetActive(false);

            enemy.OnDead.AddListener(() =>
            {
                if (enemies.Remove(enemy))               // 중복 사망 호출 방어
                {
                    OnAliveChanged?.Invoke();
                    StartCoroutine(CoReturnToPoolEnemy(enemy));
                }
            });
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
        OnAliveChanged?.Invoke();
    }

    private Enemy GetRandomEnemyPrefab()
    {
        int randomValue = UnityEngine.Random.Range(0, 100);

        if (randomValue < 60) return enemyPrefab[0];      // Normal
        else if (randomValue < 80) return enemyPrefab[1]; // Tank
        else return enemyPrefab[2];                       // Speeder
    }

    private IEnumerator CoReturnToPoolEnemy(Enemy enemy)
    {
        yield return new WaitForSeconds(5f);

        enemy.gameObject.SetActive(false);
        if (!enemyPool.Contains(enemy)) enemyPool.Add(enemy);
    }
}