using TMPro;
using UnityEngine;

public class ScoreUI : MonoBehaviour
{
    [SerializeField]
    TextMeshProUGUI scoreUI = null;

    private ScoreManager scoreManager;

    void Start()
    {
        scoreManager = FindAnyObjectByType<ScoreManager>();
    }
    void Update()
    {
        if (scoreManager == null)
            return;


        scoreUI.text = $"<size=70%>ÉXÉRÉA</size>\n" + scoreManager.GetScore();

    }
}