using UnityEngine;
using UnityEngine.UI;

public class LifeUI : MonoBehaviour
{
    [SerializeField] Image[] lifeImages = null;

    const int MAX_LIFE = 3;

    [SerializeField] Sprite life; // ‰æ‘œƒf[ƒ^‚ğ“ü‚ê‚ê‚é

    void Start()
    {
        Life(MAX_LIFE);
    }

    public void Life(int _life)
    {
        for (int i = 0; i < MAX_LIFE; i++)
        {
            lifeImages[i].sprite = life;
            Color color = lifeImages[i].color;

            if (i < _life)
            {
                color.a = 1.0f;
            }
            else
            {
                color.a = 0.3f;
            }

            lifeImages[i].color = color;
        }
    }
}
