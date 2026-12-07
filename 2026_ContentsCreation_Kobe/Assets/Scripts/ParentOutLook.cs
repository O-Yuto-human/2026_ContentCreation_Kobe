using System;

using System.Collections;

using UnityEngine;

public class ParentOutLook : MonoBehaviour

{

    [SerializeField]

    private NavMeshRoute navMeshRoute;//親お化けを停止・再開させるため

    [SerializeField]
    private ScoreUI scoreUI;

    [Header("プレイヤー")]

    [SerializeField] private Transform player;//プレイヤーの位置情報を所得するため

    [Header("視野角")]
    [Range(0, 60)]
    [SerializeField] private float SIGHT_ANGLE = 60f;//親お化けの視野角判定を所得するため

    [Header("視野距離")]
    [SerializeField] private float SIGHT_DISTANCE = 6.5f;//親お化けの視野距離判定を所得するため

    
    private float StopTime = 5.0f;//初回止まる時間

    private bool hasDetected = false;   // 一度検知したか
    private bool isStopping = false;    // 停止中か
    private float Timer = 0.0f;

    private float originSpeed;//元のスピード

    private int playerLife = 3;

   

    public event Action<int> OnPlayerFound;

    public bool playerVisible = false;//現在プレイヤーが見えているか否か？

    public bool playerInvincible = false;//現在プレイヤーが無敵状態か否か？

    void Start()

    {

        navMeshRoute = GetComponent<NavMeshRoute>();

        originSpeed = navMeshRoute.speed;

       

    }

    private void Update()
    {
        CheckSight();
        if (!isStopping)
        {
            navMeshRoute.ParentMove();
        }
    }

    public void CheckSight()
    {
        if (player == null)

            return;

        // ゴーストからプレイヤーへの方向

        Vector3 direction = player.position - transform.position;

        // 距離判定

        if (direction.magnitude > SIGHT_DISTANCE)
        {

            hasDetected = false;

            return;

        }

        // 角度判定

        float angle = Vector3.Angle(transform.forward, direction);

        if (angle > SIGHT_ANGLE * 0.5f)
        {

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
                    hasDetected = true;

                    //playerInvincible = 関数名();

                    //親お化け自身の停止処理
                    navMeshRoute.StopMove();
                    isStopping = true;
                    Timer = 0.0f;
                    //発見回数だけ増やす
                    playerLife--;

                    //GameManagerへ通知
                    OnPlayerFound?.Invoke(playerLife);  
                }

            }
            

        }

        if (isStopping)
        {

            Timer += Time.deltaTime;

            if (Timer >= StopTime)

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

}