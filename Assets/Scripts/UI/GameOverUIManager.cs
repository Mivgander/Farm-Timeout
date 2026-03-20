using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverUIManager : MonoBehaviour
{
    [SerializeField] private Button restartLevelButton;
    [SerializeField] private Button backToMenuButton;

    private void Start()
    {
        restartLevelButton.onClick.AddListener(OnRestartLevelButtonClick);
        backToMenuButton.onClick.AddListener(OnBackToMenuButtonClick);
        LevelManager.Instance.OnGameOver += OnGameOver_EventHandler;
        gameObject.SetActive(false);
    }

    private void OnRestartLevelButtonClick()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnBackToMenuButtonClick()
    {
        SceneManager.LoadScene(0);
    }

    private void OnGameOver_EventHandler(object sender, EventArgs e)
    {
        gameObject.SetActive(true);
    }
}
