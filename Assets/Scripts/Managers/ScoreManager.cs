using System;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    private int currentScore = 0;
    private int mineralsCollected = 0;

    public event Action<int> OnScoreChanged;
    public event Action<int> OnMineralsChanged;

    public int CurrentScore => currentScore;
    public int MineralsCollected => mineralsCollected;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddScore(int points)
    {
        currentScore += points;
        OnScoreChanged?.Invoke(currentScore);
    }

    public void AddMineral(int count = 1)
    {
        mineralsCollected += count;
        OnMineralsChanged?.Invoke(mineralsCollected);
    }

    public void ResetScore()
    {
        currentScore = 0;
        mineralsCollected = 0;
        OnScoreChanged?.Invoke(currentScore);
        OnMineralsChanged?.Invoke(mineralsCollected);
    }
}