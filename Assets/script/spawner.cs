using Unity.VisualScripting;
using UnityEngine;

public class spawner : MonoBehaviour
{
    public GameObject enemiesPrefab;
    public float spawnRate;
    public float spawnDistance;
    public float timeSpawn;

    void Update()
    {
        timeSpawn += Time.deltaTime;

        if (timeSpawn >= spawnRate) 
        {
            SpawnEnemies();
            timeSpawn = 0f;
        }
    }

    void SpawnEnemies()
    {
        Vector2 spawnPosition = Random.insideUnitCircle.normalized * spawnDistance;
        spawnPosition += (Vector2)transform.position;

        Instantiate(enemiesPrefab, spawnPosition, Quaternion.identity);
    }
}
