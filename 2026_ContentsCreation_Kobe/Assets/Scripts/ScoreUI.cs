using TMPro;
using UnityEngine;

public class ScoreUI : MonoBehaviour
{
    [SerializeField]
    private TMP_Text scoreUI;

    public void UpdateCount(int count)
    {
        scoreUI.text = "î≠å©âÒêî : " + count;
    }
}