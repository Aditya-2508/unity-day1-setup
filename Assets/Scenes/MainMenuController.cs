using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI bestScoreText;

    private const string HighScoreKey = "HighScore";

    void Start()
    {
        Time.timeScale = 1f;
        int savedBest = PlayerPrefs.GetInt(HighScoreKey, 0);

        if (bestScoreText != null)
        {
            bestScoreText.text = "Best Score: " + savedBest;
        }
    }

    public void StartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(1);
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game requested.");
        Application.Quit();
    }
}