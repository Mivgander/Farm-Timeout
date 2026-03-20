using System;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct WinConditions
{
    public int plantNumber;
    public PlantItem plant;
}

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    [SerializeField] private WinConditionsUIManager winConditionsUIManager;
    [SerializeField] private TimerController timerController;
    public float levelTimeInSeconds = 120f;
    public List<WinConditions> winConditions = new List<WinConditions>();

    public event EventHandler OnLevelComplete;
    public event EventHandler OnGameOver;

    private Dictionary<PlantItem, int> parsedWinConditions = new Dictionary<PlantItem, int>();
    private Dictionary<PlantItem, int> storedPlants = new Dictionary<PlantItem, int>();

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        foreach (WinConditions winCondition in winConditions)
        {
            if (parsedWinConditions.ContainsKey(winCondition.plant))
            {
                parsedWinConditions[winCondition.plant] += winCondition.plantNumber;
            }
            else
            {
                parsedWinConditions.Add(winCondition.plant, winCondition.plantNumber);
            }
        }

        winConditionsUIManager.InitUI(parsedWinConditions);
        timerController.OnTimerCountdownEnd += OnTimerCountdownEnd_EventHandler;
        timerController.StartCountdown(levelTimeInSeconds);
    }

    public void StorePlant(PlantItem plant)
    {
        if (storedPlants.ContainsKey(plant))
        {
            storedPlants[plant]++;
        }
        else
        {
            storedPlants.Add(plant, 1);
        }

        winConditionsUIManager.UpdateUI(parsedWinConditions, storedPlants);

        CheckWinCondition();
    }

    private void CheckWinCondition()
    {
        bool isWin = true;

        foreach (KeyValuePair<PlantItem, int> parsedWinCondition in parsedWinConditions)
        {

            int currentValue = 0;
            if (storedPlants.ContainsKey(parsedWinCondition.Key))
            {
                currentValue = storedPlants[parsedWinCondition.Key];
            }
            if (currentValue < parsedWinCondition.Value)
            {
                isWin = false;
                break;
            }
        }

        if (isWin)
        {
            LevelComplete();
        }
    }

    private void LevelComplete()
    {
        OnLevelComplete?.Invoke(this, EventArgs.Empty);
    }

    private void OnTimerCountdownEnd_EventHandler(object sender, EventArgs e)
    {
        GameOver();
    }

    private void GameOver()
    {
        OnGameOver?.Invoke(this, EventArgs.Empty);
    }
}
