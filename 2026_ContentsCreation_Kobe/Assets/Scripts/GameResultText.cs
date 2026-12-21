using UnityEngine;
using TMPro;
using System.Collections;


public class GameResultText : MonoBehaviour
{
    [SerializeField]
    private TMP_Text scoreText;

    [SerializeField]
    ScoreManager scoreManager;


    int score = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
        scoreText.gameObject.SetActive(false);
        StartCoroutine(ShowResult());
        return;
    }

    IEnumerator ShowResult()
    {

        yield return new WaitForSeconds(1f);

        int score = PlayerPrefs.GetInt("Score", 0);
        scoreText.text =  "Score\n"+ score.ToString();

        scoreText.gameObject.SetActive(true);
    }
}
