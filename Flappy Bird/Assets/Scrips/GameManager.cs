using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public GameObject gameOverPanel;
    public GameObject tapToStartText;
    public Text scoreText;
    public GameObject replayButton;

    private bool gameStarted = false;
    private bool gameOver = false;
    private int score = 0;

    void Awake()
    {
        if (instance == null) instance = this;
        Time.timeScale = 0; // berhenti sebelum mulai
    }

    // Update is called once per frame
    void Update()
    {
        if (!gameStarted && Input.GetMouseButtonDown(0))
        {
            StartGame();
        }
    }
    public void StartGame()
    {
        tapToStartText.SetActive(false);
        gameStarted = true;
        Time.timeScale = 1; // game berjalan
    }
    public void AddScore()
    {
        if (gameOver) return;
        score++;
        scoreText.text = score.ToString();
    }
    public void GameOver()
    {
        gameOver = true;
        gameOverPanel.SetActive(true);
        Time.timeScale = 0;
    }
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void ReplayGame()
    {
        // Reset scene → kembali ke awal
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
