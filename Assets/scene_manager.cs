using TMPro;
using UnityEngine;

public class SceneUIBinder : MonoBehaviour
{
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text scoreText;

    void Start()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AssignUI(timerText, scoreText);
            GameManager.Instance.ResetForNextRoom(); // Only if per-room timer
        }
    }
}
