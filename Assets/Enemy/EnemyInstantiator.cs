using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyInstantiator : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] GameObject[] enemyPrefabs;

    [Space]
    [Header("Spawn Area")]
    [SerializeField] Transform topLeft;
    [SerializeField] Transform bottomRight;

    [Space]
    [Header("Rounds")]
    [SerializeField] private int baseEnemiesPerRound = 5;
    [SerializeField] private int extraEnemiesPerRound = 2;
    [SerializeField] private float baseSpawnInterval = 1.5f;
    [SerializeField] private float spawnIntervalReduction = 0.1f;
    [SerializeField] private float minSpawnInterval = 0.4f;
    [SerializeField] private float speedIncreasePerRound = 0.15f;
    [SerializeField] private float timeBetweenRounds = 2f;

    private int currentRound = 0;
    private List<GameObject> aliveEnemies = new List<GameObject>();

    void Start()
    {
        StartCoroutine(RoundsCoroutine());
    }

    IEnumerator RoundsCoroutine()
    {
        while (true)
        {
            currentRound++;
            GameManager.Instance.ShowRound(currentRound);
            yield return new WaitForSeconds(timeBetweenRounds);

            int enemiesThisRound = baseEnemiesPerRound + extraEnemiesPerRound * (currentRound - 1);
            float spawnInterval = Mathf.Max(minSpawnInterval, baseSpawnInterval - spawnIntervalReduction * (currentRound - 1));
            float speedMultiplier = 1f + speedIncreasePerRound * (currentRound - 1);

            for (int i = 0; i < enemiesThisRound; i++)
            {
                SpawnEnemy(speedMultiplier);
                yield return new WaitForSeconds(spawnInterval);
            }

            yield return new WaitUntil(() => AllEnemiesGone());
        }
    }

    private void SpawnEnemy(float speedMultiplier)
    {
        float randX = Random.Range(topLeft.position.x, bottomRight.position.x);
        float randY = Random.Range(topLeft.position.y, bottomRight.position.y);
        Vector3 instantiationPosition = new Vector3(randX, randY, 0f);

        int unlockedTypes = Mathf.Min(currentRound, enemyPrefabs.Length);
        GameObject prefab = enemyPrefabs[Random.Range(0, unlockedTypes)];

        GameObject enemy = Instantiate(prefab, instantiationPosition, Quaternion.identity);
        enemy.GetComponent<Enemy>().SetSpeedMultiplier(speedMultiplier);
        aliveEnemies.Add(enemy);
    }

    private bool AllEnemiesGone()
    {
        aliveEnemies.RemoveAll(enemy => enemy == null);
        return aliveEnemies.Count == 0;
    }
}