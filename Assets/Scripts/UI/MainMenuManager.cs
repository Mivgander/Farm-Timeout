using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject creditsPanel;
    [SerializeField] private GameObject levelsPanel;

    [Header("Main Menu")]
    [SerializeField] private Button levelsButton;
    [SerializeField] private Button creditsButton;
    [SerializeField] private Button quitButton;

    [Header("Credits")]
    [SerializeField] private Button creditsBackButton;

    [Header("Levels")]
    [SerializeField] private Button levelOneButton;
    [SerializeField] private Button levelTwoButton;
    [SerializeField] private Button levelThreeButton;
    [SerializeField] private Button levelsBackButton;

    private void Start()
    {
        ShowMainMenu();

        levelsButton.onClick.AddListener(OnLevelsButtonClick);
        creditsButton.onClick.AddListener(OnCreditsButtonClick);
        quitButton.onClick.AddListener(OnQuitButtonClick);

        creditsBackButton.onClick.AddListener(OnMainMenuButtonClick);

        levelOneButton.onClick.AddListener(OnLevelOneButtonClick);
        levelTwoButton.onClick.AddListener(OnLevelTwoButtonClick);
        levelThreeButton.onClick.AddListener(OnLevelThreeButtonClick);
        levelsBackButton.onClick.AddListener(OnMainMenuButtonClick);
    }

    private void OnLevelsButtonClick()
    {
        mainMenuPanel.SetActive(false);
        creditsPanel.SetActive(false);
        levelsPanel.SetActive(true);
    }

    private void OnCreditsButtonClick()
    {
        mainMenuPanel.SetActive(false);
        creditsPanel.SetActive(true);
        levelsPanel.SetActive(false);
    }

    private void OnQuitButtonClick()
    {
        Application.Quit();
    }

    private void OnLevelOneButtonClick()
    {
        SceneManager.LoadScene(1);
    }

    private void OnLevelTwoButtonClick()
    {
        SceneManager.LoadScene(2);
    }

    private void OnLevelThreeButtonClick()
    {
        SceneManager.LoadScene(3);
    }

    private void OnMainMenuButtonClick()
    {
        ShowMainMenu();
    }

    private void ShowMainMenu()
    {
        mainMenuPanel.SetActive(true);
        creditsPanel.SetActive(false);
        levelsPanel.SetActive(false);
    }
}
