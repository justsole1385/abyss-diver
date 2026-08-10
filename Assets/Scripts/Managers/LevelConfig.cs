using UnityEngine;

[CreateAssetMenu(fileName = "LevelConfig_Nivel1", menuName = "Abyss Diver/Level Config")]
public class LevelConfig : ScriptableObject
{
    [Header("Configuración de Oxígeno")]
    public float maxOxygen = 100f;
    public float oxygenDrainRate = 4f;

    [Header("Objetivo del Nivel")]
    public int targetMinerals = 10;

    [Header("Generación de Objetos")]
    public float spawnInterval = 3.5f;
    public int maxActiveSpawnedObjects = 6;
}