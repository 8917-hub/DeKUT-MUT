using UnityEngine;
using TMPro;
using System.IO;

public class UIManager : MonoBehaviour
{
    [Header("UI Text Elements")]
    [Tooltip("Reference to the TextMeshPro component showing the countdown timer.")]
    [SerializeField] private TMP_Text timerText;

    [Tooltip("Reference to the TextMeshPro component showing the score.")]
    [SerializeField] private TMP_Text scoreText;

    private int currentScore = 0;
    private string scoreFilePath;

    private void Awake()
    {
        scoreFilePath = Path.Combine(Application.persistentDataPath, "score.json");
        LoadScore();
        UpdateScoreText();
    }

    /// <summary>
    /// Updates the timer display in MM:SS format.
    /// </summary>
    public void UpdateTimerDisplay(float timeInSeconds)
    {
        int minutes = Mathf.FloorToInt(timeInSeconds / 60f);
        int seconds = Mathf.FloorToInt(timeInSeconds % 60f);
        timerText.text = $"Time: {minutes:D2}:{seconds:D2}";
    }

    /// <summary>
    /// Adds to the current score and updates the display and JSON file.
    /// </summary>
    public void AddScore(int amount)
    {
        currentScore += amount;
        SaveScore();
        UpdateScoreText();
    }

    /// <summary>
    /// Resets score to 0, updates display and JSON file.
    /// </summary>
    public void ResetScore()
    {
        currentScore = 0;
        SaveScore();
        scoreText.text = "Score: 0";
    }

    /// <summary>
    /// Clears the timer display.
    /// </summary>
    public void ClearTimer()
    {
        timerText.text = "Time: 00:00";
    }

    /// <summary>
    /// Updates the score UI text.
    /// </summary>
    private void UpdateScoreText()
    {
        scoreText.text = $"Score: {currentScore}";
    }

    /// <summary>
    /// Loads score from a JSON file if it exists.
    /// </summary>
    private void LoadScore()
    {
        if (File.Exists(scoreFilePath))
        {
            string json = File.ReadAllText(scoreFilePath);
            ScoreData data = JsonUtility.FromJson<ScoreData>(json);
            currentScore = data.score;
        }
    }

    /// <summary>
    /// Saves the current score to a JSON file.
    /// </summary>
    private void SaveScore()
    {
        ScoreData data = new ScoreData { score = currentScore };
        string json = JsonUtility.ToJson(data);
        File.WriteAllText(scoreFilePath, json);
    }

    [System.Serializable]
    private class ScoreData
    {
        public int score;
    }
}
