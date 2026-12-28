using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    int score = 0;

    private void Awake()
    {

        Debug.Log($"ScoreManager Awake : {GetInstanceID()}");

        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    //åªç›ÇÃÉXÉRÉAÇéÊìæ
    public int GetScore()
    {
        return score;
    }

    public void AddScore(int add_score)
    {
        score += add_score;
        Debug.Log($"AddScore {score}");
    }

    public void ResetScore()
    {
        Debug.Log("ResetScore");
        score = 0;
    }
}
