using System.Collections.Generic;
using UnityEngine;

public class LevelObjectSpawner : MonoBehaviour
{
    [Header("Configuración de Nivel")]
    [SerializeField] private LevelConfig levelConfig;

    [Header("Prefabs a Generar")]
    [SerializeField] private GameObject[] collectiblePrefabs;

    [Header("Puntos de Aparición")]
    [SerializeField] private Transform[] spawnPoints;

    private float spawnTimer = 0f;
    private List<GameObject> activeObjects = new List<GameObject>();

    private void Update()
    {
        if (levelConfig == null || spawnPoints == null || spawnPoints.Length == 0 || collectiblePrefabs == null || collectiblePrefabs.Length == 0) 
            return;

        activeObjects.RemoveAll(item => item == null);

        spawnTimer += Time.deltaTime;

        if (spawnTimer >= levelConfig.spawnInterval)
        {
            spawnTimer = 0f;

            if (activeObjects.Count < levelConfig.maxActiveSpawnedObjects)
            {
                SpawnRandomCollectible();
            }
        }
    }

    private void SpawnRandomCollectible()
    {
        int randomPointIndex = Random.Range(0, spawnPoints.Length);
        int randomPrefabIndex = Random.Range(0, collectiblePrefabs.Length);

        Transform spawnPoint = spawnPoints[randomPointIndex];
        GameObject prefab = collectiblePrefabs[randomPrefabIndex];

        if (prefab == null || spawnPoint == null)
        {
            Debug.LogWarning("LevelObjectSpawner: Se intentó generar un objeto pero el Prefab o SpawnPoint es nulo.");
            return;
        }

        GameObject newObject = Instantiate(prefab, spawnPoint.position, Quaternion.identity);
        
        if (string.IsNullOrEmpty(newObject.tag) || newObject.CompareTag("Untagged"))
        {
            newObject.tag = "Collectible";
        }

        activeObjects.Add(newObject);
    }
}