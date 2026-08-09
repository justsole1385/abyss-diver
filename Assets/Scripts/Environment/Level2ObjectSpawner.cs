using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SpawnGroup
{
    public string groupName;
    public List<Transform> spawnPoints = new List<Transform>();
    public List<GameObject> prefabs = new List<GameObject>();
    public int minSpawnCount;
    public int maxSpawnCount;
}

public class Level2ObjectSpawner : MonoBehaviour
{
    [SerializeField] private List<SpawnGroup> spawnGroups = new List<SpawnGroup>();

    private void Start()
    {
        SpawnAll();
    }

    public void SpawnAll()
    {
        var usedPoints = new HashSet<Transform>();

        foreach (var group in spawnGroups)
        {
            SpawnGroupObjects(group, usedPoints);
        }
    }

    private void SpawnGroupObjects(SpawnGroup group, HashSet<Transform> usedPoints)
    {
        if (group == null)
        {
            return;
        }

        var availablePoints = GetAvailablePoints(group.spawnPoints, usedPoints);
        var availablePrefabs = GetAvailablePrefabs(group.prefabs);

        if (availablePoints.Count == 0 || availablePrefabs.Count == 0)
        {
            return;
        }

        var minimum = Mathf.Max(0, group.minSpawnCount);
        var maximum = Mathf.Max(minimum, group.maxSpawnCount);

        if (group.maxSpawnCount < group.minSpawnCount)
        {
            Debug.LogWarning($"Spawn group '{group.groupName}' has maxSpawnCount below minSpawnCount.", this);
        }

        maximum = Mathf.Min(maximum, availablePoints.Count);
        minimum = Mathf.Min(minimum, maximum);

        var spawnCount = Random.Range(minimum, maximum + 1);

        for (var i = 0; i < spawnCount; i++)
        {
            var pointIndex = Random.Range(0, availablePoints.Count);
            var point = availablePoints[pointIndex];
            availablePoints.RemoveAt(pointIndex);
            usedPoints.Add(point);

            var prefab = availablePrefabs[Random.Range(0, availablePrefabs.Count)];
            Instantiate(prefab, point.position, point.rotation);
        }
    }

    private static List<Transform> GetAvailablePoints(
        List<Transform> configuredPoints,
        HashSet<Transform> usedPoints)
    {
        var availablePoints = new List<Transform>();
        var uniquePoints = new HashSet<Transform>();

        if (configuredPoints == null)
        {
            return availablePoints;
        }

        foreach (var point in configuredPoints)
        {
            if (point != null && !usedPoints.Contains(point) && uniquePoints.Add(point))
            {
                availablePoints.Add(point);
            }
        }

        return availablePoints;
    }

    private static List<GameObject> GetAvailablePrefabs(List<GameObject> configuredPrefabs)
    {
        var availablePrefabs = new List<GameObject>();

        if (configuredPrefabs == null)
        {
            return availablePrefabs;
        }

        foreach (var prefab in configuredPrefabs)
        {
            if (prefab != null)
            {
                availablePrefabs.Add(prefab);
            }
        }

        return availablePrefabs;
    }
}
