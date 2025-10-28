using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highScoreText;
    public TextMeshProUGUI highScoreMsgText;
    public Button HomeBtn;
    public Button RestartBtn;

    private GameManager gameManager;
    void Start()
    {
        gameManager = GameManager.instance;
        if (scoreText != null)
            scoreText.gameObject.SetActive(true);

        if (RestartBtn != null)
            RestartBtn.gameObject.SetActive(false);
        if (HomeBtn != null)
            HomeBtn.gameObject.SetActive(false);
        if (highScoreText != null)
            highScoreText.gameObject.SetActive(false);
        if (highScoreMsgText != null)
            highScoreMsgText.gameObject.SetActive(false);

        if (RestartBtn != null)
            RestartBtn.onClick.AddListener(OnRestartButtonClicked);
        if (HomeBtn != null)
            HomeBtn.onClick.AddListener(OnHomeButtonClicked);
    }

    public void SetRestart()
    {
        if (RestartBtn != null)
            RestartBtn.gameObject.SetActive(true);
    }

    public void SetHome()
    {
        if (HomeBtn != null)
            HomeBtn.gameObject.SetActive(true);
    }

    public void UpdateScore(int score)
    {
        if (scoreText != null)
            scoreText.text = score.ToString();
    }

    public void UpdateHighScore(int highScore)
    {
        if (highScoreText != null)
            highScoreText.text = highScore.ToString();

        if (highScoreText != null)
            highScoreText.gameObject.SetActive(true);
        if (highScoreMsgText != null)
            highScoreMsgText.gameObject.SetActive(true);
        if (scoreText != null)
            scoreText.gameObject.SetActive(false);
    }

    private void OnRestartButtonClicked() //재시작
    {
        Debug.Log("Restart Button Clicked");
        gameManager.RestartGame();
    }

    private void OnHomeButtonClicked() //홈으로
    {
        Debug.Log("Home Button Clicked");
        SceneManager.LoadScene("MainScene");
    }

}
