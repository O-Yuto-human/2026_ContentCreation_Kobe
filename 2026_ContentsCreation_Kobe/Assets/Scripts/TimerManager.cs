using UnityEngine;

public class TimerManager : MonoBehaviour
{
    int minutes = 0;
    int seconds = 0;
    float timer = 300.0f;
    bool hasPlayedTimeElapsed = false;
    bool hasPlayedTimeWarning = false;

    [SerializeField] SEManager seManager;
    TimerUI timerUI;

    private void Start()
    {
        timerUI = GetComponent<TimerUI>();
    }

    private void Update()
    {
        timerUI.Timer(minutes, seconds);
    }

    public (int,int) TimerCalc() // ƒ^ƒvƒ‹(2ŒÂ’l‚ð•Ô‚·)
    {
        if (timer > 0)
        {
            timer -= Time.deltaTime;
        }
        else
        {
            timer = 0;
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

        return (minutes,seconds);
    }
}
