
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    public GameObject instructionPanel;

    void Start()
    {
        Time.timeScale = 0f;

        if (instructionPanel != null)
            instructionPanel.SetActive(true);
    }

    public void StartGame()
    {
        instructionPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}
