using UnityEngine;

public class ResultBGM : MonoBehaviour
{
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip bgm;

    private void Start()
    {
        audioSource.clip = bgm;
        audioSource.loop = true;
        audioSource.Play();
    }
}