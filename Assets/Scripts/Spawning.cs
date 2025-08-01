using UnityEngine;

public class Spawning : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform tower;
    public float spawnRadius = 20f;
    public float spawnInterval = 3f;

    void Start()
    {
        InvokeRepeating(nameof(SpawnEnemy), 1f, spawnInterval);
    }

    void SpawnEnemy()
    {
        Vector3 randomPos = Random.insideUnitSphere * spawnRadius;
        randomPos.y = 0;
        randomPos += transform.position;

        GameObject enemy = Instantiate(enemyPrefab, randomPos, Quaternion.identity);

        Enemy enemyScript = enemy.GetComponent<Enemy>();
        if (enemyScript != null)
        {
            enemyScript.tower = tower;
        }

        enemy.tag = "Enemy";
    }
}
