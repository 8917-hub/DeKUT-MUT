using UnityEngine;
using TMPro;
using System.IO;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public float totalTime = 0f;
    public float timeRemaining = 300f; // Default per level
    public int totalScore = 0;

    public TMP_Text timerText;
    public TMP_Text scoreText;

    public int score => totalScore; // For compatibility with scripts expecting .score

    public bool isGameActive = true;
    private string scoreFilePath;

    private void Awake()
    {
        scoreFilePath = Path.Combine(Application.persistentDataPath, "score.json");
        ClearScoreFile(); // Clears the score at game start

        // Singleton setup
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject); // Prevent duplicates
        }
    }

    public void ClearScoreFile()
    {
        try
        {
            File.WriteAllText(scoreFilePath, "{}"); // Or "[]" for an empty array
            Debug.Log("[GameManager] Score file cleared.");
        }
        catch (IOException e)
        {
            Debug.LogError("[GameManager] Failed to clear score file: " + e.Message);
        }
    }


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
        if (timerText == null) return;

        int minutes = Mathf.FloorToInt(timeRemaining / 60f);
        int seconds = Mathf.FloorToInt(timeRemaining % 60f);
        timerText.text = $"Time: {minutes:00}:{seconds:00}";
    }

    private void GameOver()
    {
        Debug.Log("⏰ Time's up!");
        // Optional: Handle game over (show UI, disable input, etc.)
    }

    public void AddScore(int amount)
    {
        totalScore += amount;
        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = $"Score: {totalScore}";
        }
    }

    public void AddTimeUsed(float timeUsed)
    {
        totalTime += timeUsed;
        Debug.Log($"⏱️ Total time used so far: {totalTime:F2} seconds");
    }

    /// <summary>
    /// Called when transitioning to a new room/level.
    /// Records time used and resets for next round.
    /// </summary>
    public void RecordLevelCompletion()
    {
        float timeUsedThisRoom = 300f - timeRemaining;
        totalTime += timeUsedThisRoom;
        Debug.Log($"✅ Room complete. Time used: {timeUsedThisRoom:F2}s | Total: {totalTime:F2}s");

        ResetForNextRoom();
    }

    public void ResetForNextRoom()
    {
        timeRemaining = 300f;
        isGameActive = true;
    }

    /// <summary>
    /// Assigns external UI elements (e.g. from a scene's UIManager).
    /// </summary>
    public void AssignUI(TMP_Text timer, TMP_Text score)
    {
        timerText = timer;
        scoreText = score;
        UpdateTimerUI();
        UpdateScoreUI();
    }
}
