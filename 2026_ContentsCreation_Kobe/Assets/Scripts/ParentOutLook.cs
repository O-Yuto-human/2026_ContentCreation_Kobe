using System;

using System.Collections;

using UnityEngine;

public class ParentOutLook : MonoBehaviour
{
    

    [SerializeField]
    private NavMeshRoute navMeshRoute;//親お化けの移動を管理＆移動・停止・再開を行う

    [SerializeField] 
    PlayerController playerController = null;

    [SerializeField]
    private EffectManager effectManager;

    private GameObject angryEffect;

   
    [Header("プレイヤー")]

    [SerializeField] private Transform player;//プレイヤーの位置情報を所得するため

    
    private const float SIGHT_ANGLE = 100f;//親お化けの視野角判定を所得するため

    
    private const float SIGHT_DISTANCE = 12.0f;//親お化けの視野距離判定を所得するため


    private float freezeTime = 1.0f;//初回止まる時間

    private bool isStopping = false;    // 現在停止中か
    private float timer = 0.0f;

    bool IsFound = false;

    //private float originSpeed;//元のスピード




    public event Action OnPlayerFound;  //親お化けがプレイヤーを見つけた際のイベント




    void Start()
    {

        navMeshRoute = GetComponent<NavMeshRoute>();//NavMeshRouteを取得

        //originSpeed = navMeshRoute.speed;//速度を保存

        playerController = player.GetComponent<PlayerController>();//PlayerControllerを取得

    }

     void Update()
    {
        CheckSight();
        ShowAngryMark();//エフェクトを表示させる関数
        HideAngryMark();//エフェクトを削除させる関数
    }



    public void CheckSight()
    {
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

        if (player == null)
        {
            return;
        }

        // プレイヤーのColliderを取得
        CapsuleCollider playerCollider = player.GetComponent<CapsuleCollider>();

        //親お化けの目の位置
        Vector3 eyePos = transform.position + Vector3.up * 1.5f;
        Vector3 targetPos;

       


        if (playerCollider != null)
        {
            // Colliderの中心を狙う
            targetPos = playerCollider.bounds.center;
        }
        else
        {
            // Colliderが無ければTransform位置
            targetPos = player.position;
        }

        Vector3 direction = targetPos - eyePos;

        // 距離判定

        if (direction.magnitude > SIGHT_DISTANCE)
        {

            
            return;
        }

        // 角度判定

        float angle = Vector3.Angle(transform.forward, direction);

        if (angle > SIGHT_ANGLE * 0.5f)
        {

            
            return;

        }


        Debug.DrawRay(eyePos, direction.normalized * direction.magnitude, Color.red);

        RaycastHit hit;

        if (Physics.Raycast(eyePos, direction.normalized, out hit, direction.magnitude))
        {
            if (hit.transform == player && !playerController.IsInvincible())
            {
                FieldProcess();
            }
        }

    }


    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player") && !playerController.IsInvincible())
        {
            FieldProcess();
        }
    }
   

    void FieldProcess()
    {
        
        // 親お化け停止
        navMeshRoute.StopMove();
        isStopping = true;

        if (angryEffect == null)
        {
            angryEffect = effectManager.ShowAngry(transform);
        }
        OnPlayerFound?.Invoke();
    }

    void ShowAngryMark()
    {
        if (playerController.IsInvincible())
        {
            if (angryEffect == null)
            {
                angryEffect = effectManager.ShowAngry(transform);
            }
        }
    }

    void HideAngryMark()
    {
        if (angryEffect != null)
        {
            effectManager.HideEffect(angryEffect);
            angryEffect = null;
        }
    }
    
}