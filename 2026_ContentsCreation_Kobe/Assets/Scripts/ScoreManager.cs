using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    int score = 0;

    private void Awake()
    {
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
        score = 0;
    }
}
