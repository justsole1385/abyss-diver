using System.Collections.Generic;
using UnityEngine;

public class LevelObjectSpawner : MonoBehaviour
{
    [Header("Configuración de Nivel")]
    [SerializeField] private LevelConfig levelConfig;

    [Header("Prefabs por categoría")]
    [SerializeField] private GameObject[] mineralPrefabs;
    [SerializeField] private GameObject[] oxygenPrefabs;
    [SerializeField] private GameObject[] threatPrefabs;

    [Header("Puntos de Aparición Seguros")]
    [SerializeField] private Transform spawnPointsRoot;

    private readonly List<GameObject> activeObjects = new List<GameObject>();
    private readonly List<Transform> availableSpawnPoints = new List<Transform>();

    private void Start()
    {
        SpawnInitialLayout();
    }

    private void SpawnInitialLayout()
    {
        if (levelConfig == null || spawnPointsRoot == null)
        {
            Debug.LogWarning("LevelObjectSpawner: falta la configuración del nivel o SpawnPoints.");
            return;
        }

        availableSpawnPoints.Clear();
        foreach (Transform spawnPoint in spawnPointsRoot)
        {
            if (spawnPoint != null)
                availableSpawnPoints.Add(spawnPoint);
        }

        SpawnCategory(mineralPrefabs, levelConfig.minMineralSpawns, levelConfig.maxMineralSpawns);
        SpawnCategory(oxygenPrefabs, levelConfig.minOxygenSpawns, levelConfig.maxOxygenSpawns);
        SpawnCategory(threatPrefabs, levelConfig.minThreatSpawns, levelConfig.maxThreatSpawns);
    }

    private void SpawnCategory(GameObject[] prefabs, int minimum, int maximum)
    {
        if (prefabs == null || prefabs.Length == 0 || availableSpawnPoints.Count == 0)
            return;

        int count = Mathf.Min(Random.Range(minimum, maximum + 1), availableSpawnPoints.Count);
        for (int i = 0; i < count; i++)
        {
            int pointIndex = Random.Range(0, availableSpawnPoints.Count);
            int prefabIndex = Random.Range(0, prefabs.Length);
            Transform spawnPoint = availableSpawnPoints[pointIndex];
            GameObject prefab = prefabs[prefabIndex];

            availableSpawnPoints.RemoveAt(pointIndex);

            if (prefab == null)
                continue;

            activeObjects.Add(Instantiate(prefab, spawnPoint.position, prefab.transform.rotation));
        }
    }
}