using UnityEngine;

/// <summary>
/// Guarda y recupera el puntaje maximo usando PlayerPrefs.
/// No depende de ScoreManager: solo expone metodos para consultar
/// y actualizar el record; quien lleve el puntaje actual (ScoreManager,
/// de Xavier) decide cuando llamar a TrySetHighScore.
/// </summary>
public static class HighScoreManager
{
    private const string HighScoreKey = "AbyssDiver_HighScore";

    /// <summary>Devuelve el puntaje maximo guardado (0 si no hay ninguno).</summary>
    public static int GetHighScore()
    {
        return PlayerPrefs.GetInt(HighScoreKey, 0);
    }

    /// <summary>
    /// Si el puntaje dado supera al guardado, lo reemplaza.
    /// Devuelve true si se establecio un nuevo record.
    /// </summary>
    public static bool TrySetHighScore(int score)
    {
        int currentHighScore = GetHighScore();
        if (score <= currentHighScore) return false;

        PlayerPrefs.SetInt(HighScoreKey, score);
        PlayerPrefs.Save();
        return true;
    }

    /// <summary>Reinicia el record a 0 (util para pruebas o un boton de "borrar datos").</summary>
    public static void ResetHighScore()
    {
        PlayerPrefs.DeleteKey(HighScoreKey);
    }
}
