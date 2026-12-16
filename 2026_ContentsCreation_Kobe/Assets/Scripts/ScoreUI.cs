using TMPro;
using UnityEngine;

public class ScoreUI : MonoBehaviour
{
    [SerializeField]
    private TMP_Text scoreUI;

    [SerializeField]
    ScoreManager scoreManager;
  

    
    void Update()
    {
         
        scoreUI.text = "Score:" + scoreManager.GetScore();

    }  
    
    
}