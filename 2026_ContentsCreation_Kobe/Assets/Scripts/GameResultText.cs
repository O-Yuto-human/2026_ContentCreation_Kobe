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


    int score;
    int rank;
    string rankLetter;

    float timer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        // 保存したスコアを読み込む
        int score = PlayerPrefs.GetInt("Score", 0);

        // ランクを保存（必要なら）
        int rank = PlayerPrefs.GetInt("rank", 0);
        

        if (score >= 1000)
            rank = 0; // S
        else if (score >= 800)
            rank = 1; // A
        else if (score >= 600)
            rank = 2; // B
        else if (score >= 400)
            rank = 3; // C
        else
            rank = 4; // D

     
        switch (rank)
        {
            case 0: rankLetter = "S"; break;
            case 1: rankLetter = "A"; break;
            case 2: rankLetter = "B"; break;
            case 3: rankLetter = "C"; break;
            case 4: rankLetter = "D"; break;
            default: rankLetter = "E"; break;
        }
    }
    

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