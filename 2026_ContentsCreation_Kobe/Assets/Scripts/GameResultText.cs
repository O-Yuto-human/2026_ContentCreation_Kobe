using UnityEngine;
using TMPro;
using System.Collections;


public class GameResultText : MonoBehaviour
{
    [SerializeField]
    private TMP_Text scoreText;
    [SerializeField]
    private TMP_Text rankText;

    [SerializeField]
    ScoreManager scoreManager;


    int score = 0;
    string rankLetter;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        score = PlayerPrefs.GetInt("Score", 0);

        int rank = PlayerPrefs.GetInt("rank", 0);

        switch (rank)
        {
            case 0: rankLetter = "S"; break;
            case 1: rankLetter = "A"; break;
            case 2: rankLetter = "B"; break;
            case 3: rankLetter = "C"; break;
            default: rankLetter = "D"; break;
        }
    }

    float timer;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= 2f)
        {
            scoreText.text = "Score\n" + score;
        }

        if (timer >= 4f)
        {
            rankText.text = "Rank\n" + rankLetter;
        }
    }
}