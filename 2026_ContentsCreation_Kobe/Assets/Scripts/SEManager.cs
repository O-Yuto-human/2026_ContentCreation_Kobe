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
    [SerializeField] AudioClip phone;            // 電話
    [SerializeField] AudioClip lightSwitch;            // 消灯
    [SerializeField] AudioClip coutellerie;            // カトラリーポルターガイスト
    [SerializeField] AudioClip timeElapsed;       // 一定時間経過
    [SerializeField] AudioClip timeWarning;       // 残り時間僅か
    [SerializeField] AudioClip coolTime;          // クールタイム中のアクション

    int humanModel = 2;

    // それぞれのオブジェクトから鳴らすときのみ、それぞれのAudioSourceを引数としてもらう
    // ループさせるときのみ、loop = true,Play()　それ以外はPlayOneShot();

    public void PlayDetected()
    {
        audioSource.PlayOneShot(detected[Random.Range(0,detected.Length)]);
    }

    public void PlayWalkHuman(AudioSource _source)
    {
        // 毎フレーム呼びだすので、ちゃんとループするように 
        if (_source.clip == walkHuman && _source.isPlaying)
        {
            return;
        }

        _source.clip = walkHuman;
        _source.loop = true;
        _source.Play();
    }

    public void StopWalkHuman(AudioSource _source)
    {
        if (_source.clip == walkHuman)
        {
            _source.Stop();
        }
    }

    public void PlayStartle(AudioSource _source)
    {
        _source.PlayOneShot(startle[Random.Range(0, startle.Length)]);
    }

    public void PlayHumanReaction(AudioSource _source, bool is_male)
    {
        if (is_male)
        {
            _source.PlayOneShot(humanReaction[Random.Range(0, humanModel)]);
        }
        else
        {
            _source.PlayOneShot(humanReaction[Random.Range(humanModel, humanReaction.Length)]);
        }
    }

    public void PlayEscapeHuman(AudioSource _source)
    {
        _source.clip = escapeHuman;
        _source.loop = true;
        _source.Play();
    }

    public void PlayHiddenHuman(AudioSource _source)
    {
        if (_source.clip == hiddenHuman && _source.isPlaying)
        {
            return;
        }

        _source.clip = hiddenHuman;
        _source.loop = true;
        _source.Play();
    }

    public void PlayFreezePlayer()
    {
        audioSource.PlayOneShot(freezePlayer);
    }

    public void PlayTimeElapsed()
    {
        audioSource.PlayOneShot(timeElapsed);
    }

    public void PlayTimeWarning()
    {
        audioSource.PlayOneShot(timeWarning);
    }

    public void PlayCoolTime()
    {
        audioSource.PlayOneShot(coolTime);
    }

    public void PlayPhone()
    {
        audioSource.PlayOneShot(phone);
    }

    public void PlayLight()
    {
        audioSource.PlayOneShot(lightSwitch);
    }

    public void PlayCoutellerie()
    {
        audioSource.PlayOneShot(coutellerie);
    }
}

