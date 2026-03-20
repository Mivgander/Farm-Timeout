using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenuManager : MonoBehaviour
{
    public static PauseMenuManager Instance { get; private set; }

    public EventHandler GamePaused;
    public EventHandler GameResumed;

    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button restartLevelButton;
    [SerializeField] private Button backToMenuButton;

    private PlayerInputActions inputActions;

    private void Awake()
    {
        inputActions = new PlayerInputActions();
        resumeButton.onClick.AddListener(OnResumeButtonClick);
        restartLevelButton.onClick.AddListener(OnRestartLevelButtonClick);
        backToMenuButton.onClick.AddListener(OnBackToMenuButtonClick);
        pauseMenu.SetActive(false);

        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void OnEnable()
    {
        inputActions.Enable();
        inputActions.UI.Pause.performed += OnPauseClick;
    }

    private void OnDisable()
    {
        inputActions.UI.Pause.performed -= OnPauseClick;
        inputActions.Disable();
    }

    private void OnPauseClick(InputAction.CallbackContext context)
    {
        if (!pauseMenu.activeInHierarchy)
        {
            PauseGame();
        }
        else
        {
            OnResumeButtonClick();
        }
    }

    private void PauseGame()
    {
        Time.timeScale = 0f;
        pauseMenu.SetActive(true);
        GamePaused?.Invoke(this, EventArgs.Empty);
    }

    private void OnResumeButtonClick()
    {
        Time.timeScale = 1f;
        pauseMenu.SetActive(false);
        GameResumed?.Invoke(this, EventArgs.Empty);
    }

    private void OnRestartLevelButtonClick()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnBackToMenuButtonClick()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }
}
