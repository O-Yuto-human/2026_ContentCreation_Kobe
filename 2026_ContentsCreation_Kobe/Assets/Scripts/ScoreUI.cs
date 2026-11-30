using TMPro;
using UnityEngine;

public class ScoreUI : MonoBehaviour
{
    [SerializeField]
    private TMP_Text scoreUI;

    public void UpdateCount(int _score)
    {
        scoreUI.text = "Score:" + _score;
    }
}