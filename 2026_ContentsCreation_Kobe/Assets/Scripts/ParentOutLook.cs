using System;

using System.Collections;

using UnityEngine;

public class ParentOutLook : MonoBehaviour
{
    

    [SerializeField]
    private NavMeshRoute navMeshRoute;//親お化けの移動を管理＆移動・停止・再開を行う

    [SerializeField] 
    PlayerController playerController = null;

   
    [Header("プレイヤー")]

    [SerializeField] private Transform player;//プレイヤーの位置情報を所得するため

    
    private const float SIGHT_ANGLE = 60f;//親お化けの視野角判定を所得するため

    
    private const float SIGHT_DISTANCE = 6.5f;//親お化けの視野距離判定を所得するため


    private float freezeTime = 1.0f;//初回止まる時間

    private bool hasDetected = false;   // 一度検知したか(毎フレームライフが減ることを防ぐため)
    private bool isStopping = false;    // 現在停止中か
    private float timer = 0.0f;

    //private float originSpeed;//元のスピード

    private int playerLife = 3;//プレイヤーの残りライフ


    public event Action<int> OnPlayerFound;//「プレイヤーを見つけた」ことを他のスクリプトへ通知するイベントのようなもの

    

    

    void Start()

    {

        navMeshRoute = GetComponent<NavMeshRoute>();//NavMeshRouteを取得

        //originSpeed = navMeshRoute.speed;//速度を保存

        playerController = player.GetComponent<PlayerController>();//PlayerControllerを取得

    }

    /*private void Update()
    {
        CheckSight();//プレイヤーが視界にいるか判定し、見つけた場合は停止やライフ減少を行う
        
    }*/

   

    /*public float OnGhostFound(int _life)//ライフ数によって停止時間などを返す関数
    {
        if (_life <= 0)
        {
            return 0.0f;
        }

        if (_life == 2)
        {
            return 1.0f;
        }

        if (_life == 1)
        {
            return 1.0f;
        }

        return 0.0f;
    }*/
 

    public void CheckSight()
    {
        if (player == null)
        {
            return;
        }
            

        

        /* 距離判定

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

        }*/

        // Rayを飛ばして壁があるかや無敵になっていいかの判定
        RaycastHit hit;

        Vector3 direction = player.position - transform.position;

        if (Physics.Raycast(transform.position, direction.normalized, out hit, SIGHT_DISTANCE))
        {
            Debug.DrawRay(transform.position, direction * SIGHT_DISTANCE, Color.red);

            if (hit.transform == player && !playerController.IsInvincible())
            {
                Debug.DrawRay(transform.position, direction * SIGHT_DISTANCE, Color.green);
                // 親お化け停止
                navMeshRoute.StopMove();
                isStopping = true;

                hasDetected = true;

                //IsInvisible();

                playerLife--;

                /*if (playerLife <= 0)
                {
                     OnPlayerFound?.Invoke(playerLife);
                     return;
                }*/
    

                OnPlayerFound?.Invoke(playerLife);

            }
        }
        if (isStopping)
        {
            timer += Time.deltaTime;

            if (timer >= freezeTime)
            {
                navMeshRoute.ResumeMove();
                isStopping = false;
                timer = 0.0f;
            }
        }

        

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
    }
}