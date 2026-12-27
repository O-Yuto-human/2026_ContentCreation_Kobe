using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    private static ScoreManager instance;
    int score = 0;

    private void Awake()
    {
        if(instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    //Œ»İ‚ÌƒXƒRƒA‚ğæ“¾
    public int GetScore()
    {
        return score;
    }

    public void AddScore(int add_score)
    {
        score += add_score;
    }

    public void ResetScore()
    {
        Debug.Log("ResetScore");
        score = 0;
    }
}
