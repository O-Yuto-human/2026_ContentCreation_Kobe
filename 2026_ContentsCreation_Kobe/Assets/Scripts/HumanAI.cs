using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class HumanAI : MonoBehaviour
{
    enum HumanStates
    {
        HIDDEN,
        PATROL,
        FLEE,
        ESCAPED
    }

    HumanStates humanStates;

    int num = -1;
    int exitNum = 0;
    float escapeSpeed = 6;
    float normalSpeed = 3;
    float stuckTimer = 0;
    bool isInvincible = false;
    bool isMale = false;

    const int HUMAN_TYPE = 2;

    bool canStartFleeCoroutine = true;
    bool canStartPatrolCoroutine = true;
    bool isFleeing;

    [SerializeField] Transform[] destinations; // 目的地
    [SerializeField] Transform[] exitPoints;
    [SerializeField] SEManager seManager = null;
    [SerializeField] PlayerController playerController = null;
    [SerializeField] SpawnSystem spawnSystem = null;
    [SerializeField] EffectManager effectManager = null;
    [SerializeField] SpriteRenderer spriteRenderer = null;
    [SerializeField] Animator animator = null;
    [SerializeField] GameObject maleModel = null;
    [SerializeField] GameObject femaleModel = null;

    Coroutine patrolCoroutine;
    NavMeshAgent navMeshAgent;
    AudioSource source;
    GameObject effect;

    private void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
        source = GetComponent<AudioSource>();

        if (CompareTag("Human"))
        {
            SetRandomDestination();
            humanStates = HumanStates.PATROL;
        }
        else if (CompareTag("HiddenHuman"))
        {
            humanStates = HumanStates.HIDDEN;
        }
        RandomModel();
        navMeshAgent.speed = normalSpeed;
    }

    void Update()
    {
        if (animator != null)
        {
            bool isMoving = navMeshAgent.velocity.magnitude > 0.01f; // 移動速度
            animator.SetBool("IsWalking", humanStates == HumanStates.PATROL && isMoving);
            animator.SetBool("IsRunning", humanStates == HumanStates.FLEE && isFleeing);
        }

        switch (humanStates)
        {
        case HumanStates.HIDDEN:
            seManager.PlayHiddenHuman(source);
            ToFlee();
            break;

        case HumanStates.PATROL:
                if (navMeshAgent.velocity.magnitude > 0.01f)
                {
                    seManager.PlayWalkHuman(source);
                }
                else
                {
                    seManager.StopWalkHuman(source);
                }

            if (HumanMoveSystem() != -1 && canStartPatrolCoroutine)
                {
                    patrolCoroutine = StartCoroutine(PatrolCoroutine());
                }
            CheckStuck();
            ToFlee();
            break;

        case HumanStates.FLEE:
            if (isFleeing)
            {
                if (IsEscaped())
                {
                    effectManager.HideEffect(effect); // 一旦エフェクトリセット
                    humanStates = HumanStates.ESCAPED;
                }
            }
            if (canStartFleeCoroutine)
            {
                canStartFleeCoroutine = false;
                seManager.PlayHumanReaction(source, isMale);
                StartCoroutine(FleeCoroutine()); // コルーチンを含んだ逃走処理開始
                seManager.PlayEscapeHuman(source);
            }
            break;

        case HumanStates.ESCAPED:
            spawnSystem.Respawn(this);
            break;
            }
    }

    void RandomModel()
    {
        isMale = Random.Range(0, HUMAN_TYPE) == 0; // Randomとifを同時に

        maleModel.SetActive(isMale);
        femaleModel.SetActive(!isMale);

        if (isMale)
        {
            animator = maleModel.GetComponent<Animator>();
        }
        else
        {
            animator = femaleModel.GetComponent<Animator>();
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
        int nextNum = Random.Range(0, destinations.Length);

        while(nextNum == num)
        {
            nextNum = Random.Range(0, destinations.Length);
        }
        num = nextNum;
        // NavMeshAgentに、指定した座標まで移動する目的地を設定する
        navMeshAgent.SetDestination(destinations[num].position);
    }

    // 巡回中の待機処理
    public IEnumerator PatrolCoroutine()
    {
        navMeshAgent.isStopped = true;
        canStartPatrolCoroutine = false;

        yield return new WaitForSeconds(5.0f);

        navMeshAgent.isStopped = false;

        canStartPatrolCoroutine = true;
        SetRandomDestination();
        patrolCoroutine = null;

    }

    // 逃げにつなげる処理

    public IEnumerator FleeCoroutine() // コルーチン 処理の途中で停止ができる。IEnumerator コルーチンを作るときに使う戻り値の型
    {
        navMeshAgent.isStopped = true;
        animator.SetTrigger("Surprised");
        effect = effectManager.ShowSurprised(transform);

        yield return new WaitForSeconds(1.0f); // yield 処理を一時中断、呼び出し元に制御を返す

        effectManager.HideEffect(effect);
        effect = effectManager.ShowPanicked(transform); // エフェクトをこちらでも保存
        isFleeing = true;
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

    void CheckStuck()
    {
        if (!navMeshAgent.pathPending &&
            !navMeshAgent.isStopped &&
            navMeshAgent.remainingDistance > navMeshAgent.stoppingDistance &&
            navMeshAgent.velocity.magnitude < 0.01f)
        {
            stuckTimer += Time.deltaTime;
            if ( stuckTimer >= 3.0f)
            {
                Debug.Log("スタック検知：目的地再設定", gameObject);
                SetRandomDestination();
                stuckTimer = 0;
            }
        }
        else
        {
            stuckTimer = 0;
        }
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

    public void Flee() // トラップ用
    {
        if (humanStates == HumanStates.PATROL || humanStates == HumanStates.HIDDEN)
        {
            if (patrolCoroutine != null)
            {
                StopCoroutine(patrolCoroutine);
                patrolCoroutine = null;
            }
            ChangeInvincibleMode();
            humanStates = HumanStates.FLEE;
        }
    }

    void ToFlee()
    {
        if (gameObject == playerController.GetTargetHuman())
        {
            playerController.ResetTargetHuman();
            Flee();
        }
    }

    // 生み出したオブジェクトに変数を渡す
    public void Initialize(Transform[] _destinations, Transform[] exit_points, SEManager se_manager, 
        PlayerController player_controller, EffectManager effect_manager, SpawnSystem spawn_system)
    {
        destinations = _destinations;
        exitPoints = exit_points;
        seManager = se_manager;
        playerController = player_controller;
        spawnSystem = spawn_system;
        effectManager = effect_manager;
    }

    public void ResetState()
    {
        navMeshAgent.speed = normalSpeed;
        isInvincible = false;
        canStartFleeCoroutine = true;
        canStartPatrolCoroutine = true;
        isFleeing = false;
        stuckTimer = 0;
        RandomModel();

        animator.Rebind(); // Animatorのバインドを再構築し、アニメーションの状態を初期化
        animator.SetBool("IsWalking", false);
        animator.SetBool("IsRunning", false);
        animator.ResetTrigger("Surprised");

        if (CompareTag("Human"))
        {
            humanStates = HumanStates.PATROL;
            SetRandomDestination();
        }
        else if (CompareTag("HiddenHuman"))
        {
            humanStates = HumanStates.HIDDEN;
        }
    }
}

