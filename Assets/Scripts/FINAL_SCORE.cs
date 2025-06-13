
using UnityEngine;
using TMPro;  // ✅ Add this for TextMeshPro

public class FinalResults : MonoBehaviour
{
    public TMP_Text finalScoreText;  // ✅ Correct type
    public TMP_Text finalTimeText;

    void Start()
    {
        if (GameManager.Instance != null)
        {
            finalScoreText.text = $"Final Score: {GameManager.Instance.score}";
            float timeUsed = GameManager.Instance.totalTime;
            int minutes = Mathf.FloorToInt(timeUsed / 60f);
            int seconds = Mathf.FloorToInt(timeUsed % 60f);
            finalTimeText.text = $"Time Used: {minutes:00}:{seconds:00}";
        }
    }
}
