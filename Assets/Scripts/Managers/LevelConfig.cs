using UnityEngine;

[CreateAssetMenu(fileName = "LevelConfig_Nivel1", menuName = "Abyss Diver/Level Config")]
public class LevelConfig : ScriptableObject
{
    [Header("Configuración de Oxígeno")]
    public float maxOxygen = 100f;
    public float oxygenDrainRate = 4f;

    [Header("Objetivo del Nivel")]
    public int targetMinerals = 3;

    [Header("Generación inicial de Nivel 1")]
    public int minMineralSpawns = 3;
    public int maxMineralSpawns = 3;
    public int minOxygenSpawns = 2;
    public int maxOxygenSpawns = 4;
    public int minThreatSpawns = 3;
    public int maxThreatSpawns = 5;
}