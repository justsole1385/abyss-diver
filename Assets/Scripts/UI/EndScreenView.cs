using TMPro;
using UnityEngine;

public class EndScreenView : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text highScoreText;

    private void OnEnable()
    {
        int score = ScoreManager.Instance != null ? ScoreManager.Instance.CurrentScore : 0;
        int highScore = HighScoreManager.GetHighScore();

        if (scoreText != null)
        {
            scoreText.text = $"SCORE: {score}";
        }

        if (highScoreText != null)
        {
            highScoreText.text = $"HIGH SCORE: {highScore}";
        }
    }
}
