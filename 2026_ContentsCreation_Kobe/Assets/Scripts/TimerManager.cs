using System;
using UnityEngine;

public class TimerManager : MonoBehaviour
{
    int minutes = 0;
    int seconds = 0;
    float timer = 300.0f;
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

    void TimerCalc() // タプル(2個値を返す)
    {
        if (timer > 0)
        {
            timer -= Time.deltaTime;
        }
        else if (timer <= 0)
        {
            timer = 0;
            OnTimeUp?.Invoke(); // null条件演算子 左辺がif(!null)→右辺実行
        }

        if (timer <= 150 && !hasPlayedTimeElapsed)
        {
            seManager.PlayTimeElapsed();
            hasPlayedTimeElapsed = true;
        }

        if (timer <= 60 && !hasPlayedTimeWarning)
        {
            seManager.PlayTimeWarning();
            hasPlayedTimeWarning = true;
        }

        minutes = Mathf.FloorToInt(timer / 60);
        seconds = Mathf.FloorToInt(timer % 60);
    }
}
