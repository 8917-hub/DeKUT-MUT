using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject instructionsPanel;

    public void StartGame()
    {
        SceneManager.LoadScene("ROOM1"); // or your first scene
    }

    public void ShowInstructions()
    {
        SceneManager.LoadScene("INSTRUCTIONS");
    }

  
    public void QuitGame()
    {
        SceneManager.LoadScene("MENU");
    }
}
