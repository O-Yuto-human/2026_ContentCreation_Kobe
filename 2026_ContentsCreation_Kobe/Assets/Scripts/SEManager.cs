using UnityEngine;

public class SEManager : MonoBehaviour
{
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip[] detected;        // 親に発見される
    [SerializeField] AudioClip parentApproach;    // 親が接近
    [SerializeField] AudioClip walkHuman;         // 人間の足音
    [SerializeField] AudioClip[] startle;         // 人間を驚かす
    [SerializeField] AudioClip[] humanReaction;   // 人間リアクション
    [SerializeField] AudioClip escapeHuman;       // 人間逃走
    [SerializeField] AudioClip hiddenHuman;       // 隠れている人間の音
    [SerializeField] AudioClip freezePlayer;      // プレイヤーの硬直
    [SerializeField] AudioClip event1;            // 電話
    [SerializeField] AudioClip event2;            // 消灯
    [SerializeField] AudioClip event3;            // カトラリーポルターガイスト
    [SerializeField] AudioClip timeElapsed;       // 一定時間経過
    [SerializeField] AudioClip timeWarning;       // 残り時間僅か
    [SerializeField] AudioClip cooltime;          // クールタイム中のアクション

    private void Start()
    {
        detected = new AudioClip[2];
        startle = new AudioClip[3];
        humanReaction = new AudioClip[4];
    }

    public void PlayDetected()
    {
        audioSource.PlayOneShot(detected[Random.Range(0,detected.Length)]);
    }
    public void PlayParentApproach()
    {
        audioSource.PlayOneShot(parentApproach);
    }
    public void PlayWalkHuman()
    {
        audioSource.PlayOneShot(walkHuman);
    }

    public void PlayStartle()
    {
        audioSource.PlayOneShot(startle[Random.Range(0, startle.Length)]);
    }

    public void PlayHumanReaction()
    {
        audioSource.PlayOneShot(humanReaction[Random.Range(0, humanReaction.Length)]);
    }
    public void PlayEscapeHuman()
    {
        audioSource.PlayOneShot(humanReaction[Random.Range(0, humanReaction.Length)]);
    }

    public void PlayEvent1()
    {
        audioSource.PlayOneShot(event1);
    }
    public void PlayEvent2()
    {
        audioSource.PlayOneShot(event2);
    }
    public void PlayEvent3()
    {
        audioSource.PlayOneShot(event3);
    }
}

