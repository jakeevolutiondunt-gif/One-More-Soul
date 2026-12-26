using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform player;

    [SerializeField] private int maxEnemies = 5;
    [SerializeField] private float spawnInterval = 3f;
    [SerializeField] private float minDistanceFromPlayer = 8f;

    [SerializeField] private float minX = -22f;
    [SerializeField] private float maxX = 22f;
    [SerializeField] private float minZ = -22f;
    [SerializeField] private float maxZ = 22f;

    private List<EnemyHealth> activeEnemies = new List<EnemyHealth>();

    private int enemiesRemaining;
    private float spawnTimer;

    public bool IsWaveComplete
    {
        get
        {
            activeEnemies.RemoveAll(enemy => enemy == null);
            return enemiesRemaining == 0 && activeEnemies.Count == 0;
        }
    }

    public void StartWave(int enemyCount)
    {
        enemiesRemaining = enemyCount;
        spawnTimer = 0f;
    }

    private void Update()
    {
        activeEnemies.RemoveAll(enemy => enemy == null);

        if (enemiesRemaining <= 0 || activeEnemies.Count >= maxEnemies)
            return;

        spawnTimer -= Time.deltaTime;

        if (spawnTimer <= 0f)
        {
            if (SpawnEnemy())
                enemiesRemaining--;

            spawnTimer = spawnInterval;
        }
    }

    private bool SpawnEnemy()
    {
        for (int i = 0; i < 30; i++)
        {
            Vector3 position = new Vector3(
                Random.Range(minX, maxX),
                0f,
                Random.Range(minZ, maxZ)
            );

            Vector2 spawnPosition = new Vector2(position.x, position.z);
            Vector2 playerPosition = new Vector2(player.position.x, player.position.z);

            if (Vector2.Distance(spawnPosition, playerPosition) >= minDistanceFromPlayer)
            {
                GameObject enemy = Instantiate(enemyPrefab, position, Quaternion.identity);
                enemy.GetComponent<EnemyAI>().SetTarget(player);

                activeEnemies.Add(enemy.GetComponent<EnemyHealth>());

                return true;
            }
        }

        return false;
    }
}