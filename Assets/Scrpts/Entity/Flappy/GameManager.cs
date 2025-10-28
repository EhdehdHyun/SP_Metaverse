using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    static GameManager gameManager;
    public static GameManager instance { get { return gameManager; } }

    private int currentScore = 0;
    private int highScore = 0;
    UIManager uiManager;

    private void Awake()
    {
        if (gameManager == null)
        {
            gameManager = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else
        {
            Destroy(this.gameObject);
            return;
        }

        uiManager = FindObjectOfType<UIManager>();
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        uiManager = FindObjectOfType<UIManager>();

        currentScore = 0;
        if (uiManager != null)
        {
            uiManager.UpdateScore(currentScore);
            uiManager.highScoreText.gameObject.SetActive(false);
            uiManager.highScoreMsgText.gameObject.SetActive(false);
        }
    }

    public void GameOver()
    {
        Debug.Log("Game Over");

        if (currentScore > highScore)
        {
            highScore = currentScore;
            SaveHighScore();
        }

        uiManager.SetRestart();
        uiManager.SetHome();
        uiManager.UpdateHighScore(highScore);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void AddScore(int score)
    {
        currentScore += score;
        uiManager.UpdateScore(currentScore);
        Debug.Log("Score: " + currentScore);
    }

    private void SaveHighScore()
    {
        PlayerPrefs.SetInt("HighScore", highScore);
        PlayerPrefs.Save();
        Debug.Log("High Score Saved: " + highScore);
    }

    private void LoadHighScore()
    {
        highScore = PlayerPrefs.GetInt("HighScore", 0);
        Debug.Log("High Score Loaded: " + highScore);
    }

    public UIManager UIManager
    {
        get { return uiManager; }
    }

}
