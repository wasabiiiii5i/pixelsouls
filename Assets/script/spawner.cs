using Unity.VisualScripting;
using UnityEngine;

public class spawner : MonoBehaviour
{
    public GameObject enemiesPrefab;
    public GameObject enemiesPrefab2;
    public float spawnRate;
    public float spawnDistance;
    public float timeSpawn;

    void Update()
    {
        timeSpawn += Time.deltaTime;

        if (timeSpawn >= spawnRate) 
        {
            SpawnEnemies();
            SpawnEnemies2();
            timeSpawn = 0f;
        }
    }

    void SpawnEnemies()
    {
        Vector2 spawnPosition = Random.insideUnitCircle.normalized * spawnDistance;
        spawnPosition += (Vector2)transform.position;

        Instantiate(enemiesPrefab, spawnPosition, Quaternion.identity);
    }

    void SpawnEnemies2()
    {
        Vector2 spawnPosition = Random.insideUnitCircle.normalized * spawnDistance;
        spawnPosition += (Vector2)transform.position;
        Instantiate(enemiesPrefab2, spawnPosition, Quaternion.identity);
    }
}
