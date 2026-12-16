using TMPro;
using UnityEngine;

public class ScoreUI : MonoBehaviour
{
    [SerializeField]
    private TMP_Text scoreUI;

    [SerializeField]
    ScoreManager scoreManager;
    int score = 0;

    
    void Update()
    {
        score += scoreManager.GetScore();

        scoreUI.text = "Score:" + score;

    }  
    
    
}