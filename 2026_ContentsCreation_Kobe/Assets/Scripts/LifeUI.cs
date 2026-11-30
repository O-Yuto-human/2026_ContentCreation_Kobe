using UnityEngine;
using UnityEngine.UI;

public class LifeUI : MonoBehaviour
{
    [SerializeField] Image[] lifeImages = null;

    const int MAX_LIFE = 3;

    [SerializeField] Sprite normalHeart; // ‰æ‘œƒf[ƒ^‚ğ“ü‚ê‚ê‚é
    [SerializeField] Sprite brokenHeart;

    public void Life(int _life)
    {
        for (int i = 0; i < MAX_LIFE; i++)
        {
            if (i < _life)
            {
                lifeImages[i].sprite = normalHeart; // ’¼‚Å‰æ‘œ‚ğ“Ë‚Á‚Ş
            }
            else
            {
                lifeImages[i].sprite = brokenHeart;
            }
        }
    }
}
