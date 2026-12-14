using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class HumanAI : MonoBehaviour
{
    enum HumanStates
    {
        Hidden,
        Patrol,
        Flee,
        Escaped
    }

    HumanStates humanStates;

    int num = 0;
    int exitNum = 0;
    float escapeSpeed = 6.0f;
    float normalSpeed = 1.0f;
    float respawnTime;
    bool isInvincible = false;

    bool isDespawned;
    bool isFleeing;
    bool isPatrolling;

    [SerializeField] Transform[] destinations; // 目的地
    [SerializeField] Transform[] exitPoints;
    [SerializeField] SEManager seManager = null;
    [SerializeField] PlayerController playerController = null;
    [SerializeField] SpawnSystem spawnSystem = null;

    NavMeshAgent navMeshAgent;
    AudioSource source;

    private void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
        source = GetComponent<AudioSource>();

        if (CompareTag("Human"))
        {
            SetRandomDestination();
            humanStates = HumanStates.Patrol;
        }
        else if (CompareTag("HiddenHuman"))
        {
            humanStates = HumanStates.Hidden;
        }
    }

    void Update()
    {
        switch (humanStates)
        {
        case HumanStates.Hidden:
            seManager.PlayHiddenHuman(source);
            ToFlee();
            break;

        case HumanStates.Patrol:
            seManager.PlayWalkHuman(source);

            if (!isPatrolling && HumanMoveSystem() != -1)
            {
                StartCoroutine(PatrolRoutine());
                isPatrolling = true;
            }
            ToFlee();
            break;

        case HumanStates.Flee:
            if (!isFleeing)
            {
                seManager.PlayHumanReaction(source);
                StartCoroutine(FleeCoroutine()); // コルーチンを含んだ逃走処理開始
                isFleeing = true;
                seManager.PlayEscapeHuman(source);
            }
            if (IsEscaped())
            {
                isFleeing = false;
                humanStates = HumanStates.Escaped;
            }
            break;

        case HumanStates.Escaped:
                /*if (isDespawned == true)
                {
                    gameObject.SetActive(false);
                    respawnTime = spawnSystem.RespawnTimer();

                    if (respawnTime <= 0)
                    {
                        spawnSystem.Respawn();
                        ChangeInvincibleMode();
                        gameObject.SetActive(true);
                        isDespawned = false;

                        if (CompareTag("Human"))
                        {
                            SetRandomDestination(); // 再度目的地設定し、コルーチンの影響を無効に
                            humanStates = HumanStates.Patrol;
                        }
                        else if (CompareTag("HiddenHuman"))
                        {
                            humanStates = HumanStates.Hidden;
                        }
                    }
                }
                else
                {
                    isDespawned = true;
                }*/
                spawnSystem.Respawn(this);
            break;
            }
    }

    public int HumanMoveSystem()
    {
        // 経路の計算が終わっているかつ、目的地までの残り距離が停止距離以下なら

        if (navMeshAgent.hasPath &&             // 目的地までの経路を持っているかつ
            !navMeshAgent.pathPending &&        // 目的地までの経路を計算中ではないかつ(bool)
            navMeshAgent.remainingDistance <=   // 目的地までの残りの距離
            navMeshAgent.stoppingDistance)      // 目的地に到着したとみなす距離
        {
            num = Random.Range(0, destinations.Length); // 将来性を踏まえて、数字ではなく変数で
            return num;
        }
        else
        {
            return -1;
        }
    }

    // 目的地設定

    public void SetRandomDestination()
    {
        num = Random.Range(0, destinations.Length);
        // NavMeshAgentに、指定した座標まで移動する目的地を設定する
        navMeshAgent.SetDestination(destinations[num].position);
    }

    // 巡回中の待機処理
    public IEnumerator PatrolCoroutine()
    {
        navMeshAgent.isStopped = true;

        yield return new WaitForSeconds(5.0f);

        navMeshAgent.isStopped = false;

        // num = Random.Range(0, destinations.Length);
        SetRandomDestination();
    }

    // 逃げにつなげる処理

    public IEnumerator FleeCoroutine() // コルーチン 処理の途中で停止ができる。IEnumerator コルーチンを作るときに使う戻り値の型
    {
        navMeshAgent.isStopped = true;

        yield return new WaitForSeconds(1.0f); // yield 処理を一時中断、呼び出し元に制御を返す

        navMeshAgent.isStopped = false;
        navMeshAgent.speed = escapeSpeed;

        exitNum = Random.Range(0, exitPoints.Length);
        navMeshAgent.SetDestination(exitPoints[exitNum].position);
    }

    // 発見されたとき

    public bool IsEscaped()
    {
        if (navMeshAgent.hasPath && // 経路を持っているか
            !navMeshAgent.pathPending && // 経路を計算中か
            navMeshAgent.pathStatus == NavMeshPathStatus.PathComplete && // 経路が完成しているか
            navMeshAgent.remainingDistance <= navMeshAgent.stoppingDistance) // 到着とみなしていい距離か
        {
            navMeshAgent.speed = normalSpeed;
            return true;
        }

        return false;
    }

    public bool ReturnInvincible()
    {
        return isInvincible;
    }

    public void ChangeInvincibleMode()
    {
        if (isInvincible)
        {
            isInvincible = false;
        }
        else
        {
            isInvincible = true;
        }
    }

    // HumanAI.csで設定したコルーチンを受け取って、終わったかチェック

    private IEnumerator PatrolRoutine()
    {
        yield return StartCoroutine(PatrolCoroutine());

        isPatrolling = false;
    }

    public void Flee() // トラップ用
    {
        if (humanStates == HumanStates.Patrol || humanStates == HumanStates.Hidden)
        {
            humanStates = HumanStates.Flee;
            ChangeInvincibleMode();
        }
        return;
    }

    void ToFlee()
    {
        if (gameObject == playerController.GetTargetHuman())
        {
            playerController.ResetTargetHuman();
            ChangeInvincibleMode();
            humanStates = HumanStates.Flee;
        }
    }

    // 生み出したオブジェクトに変数を渡す
    public void Initialize(Transform[] _destinations, Transform[] exit_points, SEManager se_manager, 
        PlayerController player_controller, SpawnSystem spawn_system)
    {
        destinations = _destinations;
        exitPoints = exit_points;
        seManager = se_manager;
        playerController = player_controller;
        spawnSystem = spawn_system;
    }
}

