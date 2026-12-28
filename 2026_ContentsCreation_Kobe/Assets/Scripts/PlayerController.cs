using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SocialPlatforms.Impl;
using static Unity.VisualScripting.Member;
public class PlayerController : MonoBehaviour
{

    //-------定数宣言-------

    private const float INTERACT_DISTANCE = 3.0f;   //インタラクト可能な距離
    private const float INVINCIBLE_TIME = 5.0f;     //無敵時間
    private const float MOVE_SPEED = 4.0f;    //移動速度

    //-------変数宣言-------
    [SerializeField] private GameObject cameraObject = null;    // 視点移動のカメラオブジェクト取得用
    private int addScore = 0;                   //スコア加算用の変数

    float p2eDistance = 0.0f;           //現在のプレイヤーと対象との距離

    bool isFreeze = false;              //プレイヤーの硬直判定を管理する変数(false = 移動可能)
    bool isInvincible = false;          //無敵判定(false = 被弾可)

    Vector3 enemyPos = Vector3.zero;    //敵の座標
    GameObject currentTarget = null;    //現在最も近いターゲット
    GameObject targetHuman = null;      //インタラクト時のターゲット
    GameObject effect;

    private Rigidbody rb;               //物理演算移用の変数

    //参照型変数
    [SerializeField]GameManager gameManager = null;
    [SerializeField]ScoreManager scoreManager = null;
    [SerializeField]EffectManager effectManager = null;
    [SerializeField]SEManager soundManager = null;

    [SerializeField]InputActionReference interactAction;
    private void Start()
    {
        rb = GetComponent<Rigidbody>();   
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        effectManager = GameObject.Find("EffectManager").GetComponent<EffectManager>();
        scoreManager = ScoreManager.Instance;
        
        //カメラがプレイヤーに付いていないとき、ゲームを終了する
        if (cameraObject == null)
        {
            Debug.Log("カメラオブジェクトが設定されていません");
            QuitGame(); 
        }

    }

    private void Update()
{
    if (interactAction.action.WasPressedThisFrame() && isFreeze == false)
    {
            Debug.Log("Interact");
            if(!isFreeze)
            Surprised();    
    }
}
    private void FixedUpdate()
    {
        //硬直中でないとき、FixedUpdate(物理演算使用の為)で移動を回す
        if (isFreeze == false)
        {
            Move();
        }
    }

    //プレイヤー移動関数
    void Move()
    {
        Vector2 stick = Vector2.zero;　//ゲームパッドのスティックを保存する変数

        if (Gamepad.current != null)
        {
            //InputSystemで左スティックの入力を取得し、保存する
            stick = Gamepad.current.leftStick.ReadValue();
        }

        Vector3 moveVec = new Vector3(stick.x, 0f, stick.y);    //スティック入力を3次元の移動ベクトルに変換
        moveVec = Vector3.ClampMagnitude(moveVec, 1f);          //移動ベクトルの大きさを最大1に制限し、斜め移動時の速度を調整

        if (moveVec.sqrMagnitude > 0.01f)   //入力をあった時
        {
            if (cameraObject == null) return;

            //カメラのY軸回転のみを取得し、移動方向の基準となる回転情報を作成
            Quaternion cameraRotation = Quaternion.Euler(0f,cameraObject.transform.eulerAngles.y,0f);

            // カメラの向きを基準に移動ベクトルを変換
            Vector3 moveDir = cameraRotation * moveVec;

            // RigidbodyのMovePositionを使用して、物理演算に合わせてキャラクターを移動
            rb.MovePosition(rb.position + moveDir * MOVE_SPEED * Time.fixedDeltaTime);

            // キャラクターの正面方向を移動方向に合わせる
            transform.forward = moveDir;
        }
        else
        {
            // 入力がない場合、物理演算による横方向の速度を停止
            rb.linearVelocity = new Vector3(0f,rb.linearVelocity.y,0f);
        }
    }


    //最も近いターゲットを探す

    void FindTarget()
    {
        List<GameObject> targets = new List<GameObject>();

        // インタラクト対象を検索
        targets.AddRange(GameObject.FindGameObjectsWithTag("Human"));
        targets.AddRange(GameObject.FindGameObjectsWithTag("HiddenHuman"));
        targets.AddRange(GameObject.FindGameObjectsWithTag("Trap"));

        GameObject nearest = null;
        float maxDistance = INTERACT_DISTANCE;

        foreach (var t in targets)
        {
            // HumanAIを取得
            HumanAI human = t.GetComponent<HumanAI>();

            // すでに驚かせた人は候補から除外
            if (human != null && human.ReturnInvincible())
            {
                continue;
            }

            // プレイヤーとの距離を取得
            float distance = Vector3.Distance(transform.position,t.transform.position);

            // 最も近い有効なターゲットを選択
            if (distance < maxDistance)
            {
                nearest = t;
                maxDistance = distance;
            }
        }

        currentTarget = nearest;
    }


    public void WasFound(int life)
    {

        float freezeTime = 0.0f;

        if (life == 2 || life == 1)
        {
            freezeTime = 5.0f;
        }

        if (freezeTime > 0.0f)      
        {
            StartCoroutine(FreezeCoroutine(freezeTime));    //コルーチン処理(一時停止)
            Invincible(freezeTime + INVINCIBLE_TIME);       //無敵時間
        }
    }

    // 一定時間プレイヤーを硬直させるコルーチン
    private IEnumerator FreezeCoroutine(float duration)
    {
        effect = effectManager.ShowParentFoundOut(transform);
        isFreeze = true;
        yield return new WaitForSeconds(1.0f);
        effectManager.HideEffect(effect);

        effect = effectManager.ShowParentOutFoundDown(transform);    //エフェクト表示
        yield return new WaitForSeconds(duration - 1);  //コルーチン動作(硬直時間 - １秒)
        effectManager.HideEffect(effect);

        isFreeze = false;
    }

    public void Invincible(float invincible_time)
    {
        if (invincible_time > 0.0f && !IsInvincible()) // 重複防止
        {
            StartCoroutine(InvincibleCoroutine(invincible_time));
        }
    }

    //硬直動作
    private IEnumerator InvincibleCoroutine(float time)
    {
        isInvincible = true;
        yield return new WaitForSeconds(time);
        isInvincible = false;
    }


    //無敵か否かを渡す関数
    public bool IsInvincible()
    {
        return isInvincible;
    }

    //驚かせる処理
    public void Surprised()
    {
        Debug.Log("Surprised");
        FindTarget();
        // ターゲットが存在しない場合は処理を中断
        if (currentTarget == null)
        {
            return;
        }

        // プレイヤーと敵の距離を取得
        p2eDistance = Vector3.Distance(transform.position, currentTarget.transform.position);

        if (p2eDistance <= 1.5f)
        {
            // HumanAIを取得
            HumanAI human = currentTarget.GetComponent<HumanAI>();
            AudioSource source = currentTarget.GetComponent<AudioSource>();

            // 無敵状態なら処理を中断
            if (human != null && human.ReturnInvincible())
            {
                //Debug.Log("もう驚かしている");
                return;
            }

            //タグで判別、追加するスコアを変える
            switch (currentTarget.tag)
            {
                case "Human":
                    addScore = 100;
                    soundManager.PlayStartle(source);
                    break;

                case "HiddenHuman":
                    addScore = 200;
                    currentTarget.GetComponent<HumanReaction>().GetTag(currentTarget.tag);
                    soundManager.PlayStartle(source);
                    break;

                case "Trap":
                    addScore = currentTarget.GetComponent<TrapManager>().TrapActivate(currentTarget.name);
                    break;
                default:
                    Debug.Log("検索エラー");
                    addScore = 0;
                    break;
            }
            //ScoreManager.csのAddScoreに、追加するスコアを渡す
            scoreManager.AddScore(addScore);
            targetHuman = currentTarget;
        }
    }

    public GameObject GetTargetHuman()
    {
        return targetHuman;
    }

    public void ResetTargetHuman()
    {
        targetHuman = null;
    }

    //エラーが発生した場合や、致命的な問題が発生した場合にゲームを終了する関数  
    private void QuitGame()
    {
        //アプリを終了
        Application.Quit();

        // Unityエディタ上でのテストプレイ時でも自動で停止させる
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}