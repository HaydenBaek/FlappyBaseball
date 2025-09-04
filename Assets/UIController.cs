using UnityEngine;
using UnityEngine.SceneManagement;

public class UIController : MonoBehaviour
{
    public BirdScript bird;
    public GameObject gameOverPanel;
    public GameObject gameStartPanel;

    static bool autoStart;
    Vector3 birdStartPos;

    void Awake()
    {
        birdStartPos = bird.transform.position;
        if (gameOverPanel) gameOverPanel.SetActive(false);
        if (gameStartPanel) gameStartPanel.SetActive(true);
        Time.timeScale = 1f;
        bird.EnterMenuState();
    }

    void Start()
    {
        if (autoStart)
        {
            autoStart = false;
            if (gameOverPanel) gameOverPanel.SetActive(false);
            if (gameStartPanel) gameStartPanel.SetActive(false);
            bird.StartGame();
        }
    }

    public void StartGame()
    {
        if (gameOverPanel) gameOverPanel.SetActive(false);
        if (gameStartPanel) gameStartPanel.SetActive(false);
        bird.StartGame();
    }

    public void PlayAgain()
    {
        autoStart = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitToMenu()
    {
        if (gameOverPanel) gameOverPanel.SetActive(false);
        bird.EnterMenuState();                       // stop gravity and movement
        bird.transform.position = birdStartPos;      // put bird back
        if (gameStartPanel) gameStartPanel.SetActive(true);
    }

    public void ShowGameOver()
    {
        if (gameOverPanel) gameOverPanel.SetActive(true);
    }
}