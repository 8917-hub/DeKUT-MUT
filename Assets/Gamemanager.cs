using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public float timeRemaining = 300f; // 5 minutes
    public int score = 0;

    public Text timerText;
    public Text scoreText;

    public bool isGameActive = true;

    private void Update()
    {
        if (!isGameActive) return;

        HandleTimer();
    }

    private void HandleTimer()
    {
        if (timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime;
            UpdateTimerUI();
        }
        else
        {
            timeRemaining = 0;
            isGameActive = false;
            GameOver();
        }
    }

    private void UpdateTimerUI()
    {
        int minutes = Mathf.FloorToInt(timeRemaining / 60f);
        int seconds = Mathf.FloorToInt(timeRemaining % 60f);
        timerText.text = $"Time: {minutes:00}:{seconds:00}";
    }

    private void GameOver()
    {
        Debug.Log("⏰ Time's up!");
        // Trigger any game over UI or logic
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        scoreText.text = $"Score: {score}";
    }
}
