using System;
using UnityEngine;

public class TimerManager : MonoBehaviour
{
    int minutes = 0;
    int seconds = 0;
    float timer = 180.0f;
    bool hasPlayedTimeElapsed = false;
    bool hasPlayedTimeWarning = false;

    public event Action OnTimeUp;

    [SerializeField] SEManager seManager;
    TimerUI timerUI;

    void Start()
    {
        timerUI = GetComponent<TimerUI>();
    }

    void Update()
    {
        TimerCalc();
        timerUI.Timer(minutes, seconds);
    }

    void TimerCalc()
    {
        if (timer > 0)
        {
            timer -= Time.deltaTime;

            if (timer <= 0)
            {
                timer = 0;
                OnTimeUp?.Invoke(); // nullðŒ‰‰ŽZŽq ¶•Ó‚ªif(!null)¨‰E•ÓŽÀs
            }
        }

        if (timer <= 90 && !hasPlayedTimeElapsed)
        {
            seManager.PlayTimeElapsed();
            hasPlayedTimeElapsed = true;
        }

        if (timer <= 30 && !hasPlayedTimeWarning)
        {
            seManager.PlayTimeWarning();
            hasPlayedTimeWarning = true;
        }

        minutes = Mathf.FloorToInt(timer / 60);
        seconds = Mathf.FloorToInt(timer % 60);
    }
}
