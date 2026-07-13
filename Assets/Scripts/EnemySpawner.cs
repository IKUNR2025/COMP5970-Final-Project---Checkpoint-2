using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform targetTower;

    public float spawnInterval = 3f;
    public int maxEnemiesToSpawn = 10;

    private float spawnTimer = 1f;
    private int enemiesSpawned = 0;

    void Update()
    {
        if (GameManager.instance != null && GameManager.instance.gameEnded)
        {
            return;
        }

        if (enemiesSpawned >= maxEnemiesToSpawn)
        {
            return;
        }

        spawnTimer -= Time.deltaTime;

        if (spawnTimer <= 0f)
        {
            SpawnEnemy();
            spawnTimer = spawnInterval;
        }
    }

    private void SpawnEnemy()
    {
        if (enemyPrefab == null)
        {
            Debug.LogWarning("Enemy Prefab is missing.");
            return;
        }

        Vector3 randomOffset = new Vector3(
            Random.Range(-3f, 3f),
            0f,
            Random.Range(-1f, 1f)
        );

        GameObject enemyObject = Instantiate(
            enemyPrefab,
            transform.position + randomOffset,
            Quaternion.identity
        );

        EnemyMovement enemyMovement = enemyObject.GetComponent<EnemyMovement>();

        if (enemyMovement != null)
        {
            enemyMovement.targetTower = targetTower;
        }

        enemiesSpawned++;
    }
}