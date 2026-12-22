using TMPro;
using UnityEngine;

public class TimerUI : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI timerTextUI = null;

    public void Timer(int _minute, int _second)
    {
        timerTextUI.text = $"<size=70%>‚Ì‚±‚è</size>\n{_minute:D2}:{_second:D2}";
    }
}