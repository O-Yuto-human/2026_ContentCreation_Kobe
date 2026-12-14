using UnityEngine;

public class SimpleSurpriseTest : MonoBehaviour
{
    [SerializeField] private ParticleSystem reactionEffect;
    [SerializeField] private Transform player;
    [SerializeField] private float triggerDistance = 2.5f;

    private bool hasPlayed = false;

    private void Awake()
    {
        if (reactionEffect == null)
        {
            reactionEffect = GetComponentInChildren<ParticleSystem>();
        }
    }

    private void Update()
    {
        if (reactionEffect == null || player == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        // 近づいたら1回再生し、離れたらリセットして何度でも検証できるようにする
        if (!hasPlayed && distance <= triggerDistance)
        {
            hasPlayed = true;
            reactionEffect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            reactionEffect.Play();
        }
        else if (hasPlayed && distance > triggerDistance + 1.0f)
        {
            hasPlayed = false;
        }
    }
}