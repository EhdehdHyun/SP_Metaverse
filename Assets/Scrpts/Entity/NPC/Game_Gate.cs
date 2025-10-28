using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Game_Gate : NPCBase
{
    [SerializeField][TextArea] private string dialogue;

    [SerializeField] private string tartgetSceneName = "MinigameScene";

    protected override void Interact()
    {
        LoadScene();
    }

    private void LoadScene()
    {
        if (!string.IsNullOrEmpty(tartgetSceneName))
        {
            Debug.Log($"씬 '{tartgetSceneName}' 로 이동합니다.");
            SceneManager.LoadScene(tartgetSceneName);
        }
        else
        {
            Debug.LogWarning("targetSceneName이 비어 있습니다! Inspector에서 설정하세요.");
        }
    }
}
