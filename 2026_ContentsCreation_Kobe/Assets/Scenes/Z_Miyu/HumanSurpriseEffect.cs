using UnityEngine;
using UnityEngine.AI;

public class HumanSurpriseEffect : MonoBehaviour
{
    [SerializeField] private ParticleSystem reactionEffect;
    [SerializeField] private float normalSpeedThreshold = 3.5f; // 通常速度より少し大きい値

    private NavMeshAgent agent;
    private bool hasTriggered = false;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        if (reactionEffect == null)
        {
            reactionEffect = GetComponentInChildren<ParticleSystem>();
        }
    }


    // Update is called once per frame
    void Update()
    {
        if (agent == null || reactionEffect == null || hasTriggered) return;

        // 驚いて逃げる（設定速度または実際の移動速度が通常より速くなった）瞬間に1回再生
        if (agent.speed > normalSpeedThreshold || agent.velocity.magnitude > normalSpeedThreshold)
        {
            hasTriggered = true;
            reactionEffect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            reactionEffect.Play();
        }
    }
}
