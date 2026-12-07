using System;

using System.Collections;

using UnityEngine;

public class ParentOutLook : MonoBehaviour
{
    

    [SerializeField]
    private NavMeshRoute navMeshRoute;//親お化けを停止・再開させるため

    [SerializeField] 
    PlayerController playerController = null;

    [SerializeField]
    private ScoreUI scoreUI;

    [Header("プレイヤー")]

    [SerializeField] private Transform player;//プレイヤーの位置情報を所得するため

    [Header("視野角")]
    [Range(0, 60)]
    [SerializeField] private float SIGHT_ANGLE = 60f;//親お化けの視野角判定を所得するため

    [Header("視野距離")]
    [SerializeField] private float SIGHT_DISTANCE = 6.5f;//親お化けの視野距離判定を所得するため


    private float freezeTime = 1.0f;//初回止まる時間

    private bool hasDetected = false;   // 一度検知したか
    private bool isStopping = false;    // 停止中か
    private float Timer = 0.0f;

    private float originSpeed;//元のスピード

    private int playerLife = 3;

    private float invinsibleTimer = 0f;

    public bool isinvisible = false;

    public bool IsPlayerFound { get; private set; }

    public event Action<int> OnPlayerFound;

    public bool playerVisible = false;//現在プレイヤーが見えているか否か？

    public bool playerInvincible = false;//現在プレイヤーが無敵状態か否か？

    void Start()

    {

        navMeshRoute = GetComponent<NavMeshRoute>();

        originSpeed = navMeshRoute.speed;

        playerController = GetComponent<PlayerController>();

    }

    private void Update()
    {
        CheckSight();
        if (!isStopping)
        {
            navMeshRoute.ParentMove();
        }
    }

    public float OnGhostFound(int life)
    {
        if (life <= 0)
        {
            return 0.0f;
        }

        if (life == 2)
        {
            return 5.0f;
        }

        if (life == 1)
        {
            return 10.0f;
        }

        return 0.0f;
    }

    

    public void CheckSight()
    {

        IsPlayerFound = false;

        if (player == null)

            return;

        // ゴーストからプレイヤーへの方向

        Vector3 direction = player.position - transform.position;

        // 距離判定

        if (direction.magnitude > SIGHT_DISTANCE)
        {

            hasDetected = false;
            IsPlayerFound = true;
            return;

        }

        // 角度判定

        float angle = Vector3.Angle(transform.forward, direction);

        if (angle > SIGHT_ANGLE * 0.5f)
        {
            IsPlayerFound = true;
            hasDetected = false;
            return;

        }



        // Rayを飛ばして壁があるかや無敵になっていいかの判定

        RaycastHit hit;

        playerVisible = false;

        if (Physics.Raycast(transform.position, direction.normalized, out hit, SIGHT_DISTANCE))
        {

            if (hit.transform == player && playerInvincible == false)
            {
                playerVisible = true;//現在プレイヤーが見えているか否か？
               
                if (!hasDetected)
                {
                    IsPlayerFound = true;
                    hasDetected = true;

                    //IsInvisible();

                    playerLife--;

                    if (playerLife <= 0)
                    {
                        OnPlayerFound?.Invoke(playerLife);
                        return;
                    }

                    // 親お化け停止
                    navMeshRoute.StopMove();
                    isStopping = true;
                    Timer = 0.0f;

                    OnPlayerFound?.Invoke(playerLife);
                    playerInvincible = true;
                }

                invinsibleTimer += Time.deltaTime;
                if(invinsibleTimer > 5.0f)
                {
                    playerInvincible = false;
                    invinsibleTimer = 0.0f;
                }

            }


        }

        if (isStopping)
        {

            Timer += Time.deltaTime;

            if (Timer >= freezeTime)
            {
                navMeshRoute.ResumeMove();
                isStopping = false;
            }

        }

        if (!playerVisible)//プレイヤーは見えていない
        {
            hasDetected = false;
        }

    }

    public void IsInvisible()
    {
        if (playerController.InvinsibleTime())
        {
            playerInvincible = true;
        }
    }
     

}