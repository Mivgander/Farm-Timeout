using System;
using TMPro;
using UnityEngine;

public class TimerController : MonoBehaviour
{
    [SerializeField] private TMP_Text timerText;
    private bool isCounting = false;
    private float countdownTimer;

    public event EventHandler OnTimerCountdownEnd;

    private void Start()
    {
        LevelManager.Instance.OnLevelComplete += OnLevelnd_EventHandler;
        LevelManager.Instance.OnGameOver += OnLevelnd_EventHandler;
    }

    private void Update()
    {
        if (!isCounting)
        {
            return;
        }

        if (countdownTimer > 0)
        {
            countdownTimer -= Time.deltaTime;
        }
        
        if (countdownTimer <= 0)
        {
            countdownTimer = 0;
            StopCountdown();
            OnTimerCountdownEnd?.Invoke(this, EventArgs.Empty);
        }

        int minutes = Mathf.FloorToInt(countdownTimer / 60f);
        int secounds = Mathf.FloorToInt(countdownTimer - minutes * 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, secounds);
    }

    public void StartCountdown(float timeCounter)
    {
        countdownTimer = timeCounter;
        isCounting = true;
    }

    public void StopCountdown()
    {
        isCounting = false;
    }

    private void OnLevelnd_EventHandler(object sender, EventArgs e)
    {
        StopCountdown();
    }
}
