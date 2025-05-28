using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("UI Text Elements")]
    [Tooltip("Reference to the TextMeshPro component showing the countdown timer.")]
    [SerializeField] private TMP_Text timerText;

    [Tooltip("Reference to the TextMeshPro component showing the score.")]
    [SerializeField] private TMP_Text scoreText;

    private int currentScore = 0;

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
    /// Adds to the current score and updates the display.
    /// </summary>
    public void AddScore(int amount)
    {
        currentScore += amount;
        scoreText.text = $"Score: {currentScore}";
    }

    /// <summary>
    /// Optionally used to reset score to 0 (e.g. between levels).
    /// </summary>
    public void ResetScore()
    {
        currentScore = 0;
        scoreText.text = "Score: 0";
    }

    /// <summary>
    /// Optionally used to clear or reset the timer UI.
    /// </summary>
    public void ClearTimer()
    {
        timerText.text = "Time: 00:00";
    }
}
