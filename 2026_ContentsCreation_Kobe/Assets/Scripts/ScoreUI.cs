using TMPro;
using UnityEngine;

public class ScoreUI : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI scoreUI = null;

    [SerializeField]
    ScoreManager scoreManager;
  

    
    void Update()
    {
         
        scoreUI.text = "ÉXÉRÉA" + scoreManager.GetScore();

    }  
    
    
}