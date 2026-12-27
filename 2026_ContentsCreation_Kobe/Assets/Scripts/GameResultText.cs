using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;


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

    public bool IsResultFinished { get; private set; } = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {

        scoreManager = FindFirstObjectByType<ScoreManager>();


        if(scoreManager != null)
        {
            score = scoreManager.GetScore();
        }
        

        // ƒ‰ƒ“ƒN”»’è
        if (score >= 1000)
            rank = 0;
        else if (score >= 800)
            rank = 1;
        else if (score >= 600)
            rank = 2;
        else if (score >= 400)
            rank = 3;
        else
            rank = 4;

        switch (rank)
        {
            case 0: rankLetter = "S"; break;
            case 1: rankLetter = "A"; break;
            case 2: rankLetter = "B"; break;
            case 3: rankLetter = "C"; break;
            case 4: rankLetter = "D"; break;
        }

       
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= 2f)
        {
            scoreText.text = "Score\n" + score;
        }

        if (timer >= 4f && !IsResultFinished)
        {
            rankText.text = "rank\n" + rankLetter;
            IsResultFinished = true;
        }
    }   
}