using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SocialPlatforms.Impl;
public class PlayerController : MonoBehaviour
{

    //-------定数宣言-------

    const float INTERACT_DISTANCE = 3.0f; //インタラクト可能な距離

    const float INVINCIBLE_TIME = 5.0f;

    //-------変数宣言-------
    [SerializeField] private GameObject cameraObject = null;    // 視点移動用のカメラオブジェクト取得用
    int addScore = 0; //スコア加算用の変数

    float p2eDistance = 0.0f;            //プレイヤーと敵の距離

    [SerializeField] private float MOVE_SPEED = 7.0f;   //移動速度


    Vector3 enemyPos = Vector3.zero;    //敵の座標
    GameObject currentTarget = null;    //現在最も近いターゲット
    GameObject targetHuman = null;

    GameManager gameManager;

    bool isFreeze = false; //プレイヤーの硬直判定を管理する変数(初期値false = 移動可能)

    bool isInvincible = false;

    bool isCoolingDown = false; // クールタイム中かどうかのフラグ


    private void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>(); 
        if (cameraObject == null)
        {
            Debug.Log("カメラオブジェクトが設定されていません");
            QuitGame(); 
        }
        /*if(Gamepad.current == null)
        {
            Debug.Log("コントローラーが接続されていません");
            QuitGame();
        }*/

    }
    private void Update()
    {
        PlayerMovement();        
    }

    public void PlayerMovement() //GameManagerから呼び出し
    {
        if (isFreeze == false)
        {
            Move();
            FindTarget();

            if(currentTarget != null)
            {
                if (Input.GetKeyDown(KeyCode.Space) ||Gamepad.current.bButton.wasPressedThisFrame)
                {
                    Surprised();
                }
            }
            
        }

        //if (Gamepad.current.aButton.wasPressedThisFrame && currentTarget != null)
        //{
    }


    void Move()
    {
        Vector2 stick = Vector2.zero;

        if (Gamepad.current != null)
        {
            stick = Gamepad.current.leftStick.ReadValue();
        }

        float inputX = stick.x;
        float inputZ = stick.y;

        Vector3 moveVec = new Vector3(inputX, 0f, inputZ);

        // 斜め移動の正規化
        if (moveVec.magnitude > 1f)
        {
            moveVec.Normalize();
        }

        if (moveVec.sqrMagnitude > 0.01f)
        {
            if (cameraObject == null)
            {
                Debug.Log("カメラオブジェクトが見つかりませんでした");
                return;
            }

            // カメラの前方向（Y軸を除外）
            Vector3 cameraForward = Vector3.Scale(
                cameraObject.transform.forward,
                new Vector3(1f, 0f, 1f)
            ).normalized;

            // カメラの右方向（Y軸を除外）
            Vector3 cameraRight = Vector3.Scale(
                cameraObject.transform.right,
                new Vector3(1f, 0f, 1f)
            ).normalized;

            // 移動方向を計算
            Vector3 moveDir =
                cameraForward * moveVec.z +
                cameraRight * moveVec.x;

            moveDir.Normalize();

            // ワールド座標で移動
            transform.Translate(
                moveDir * MOVE_SPEED * Time.deltaTime,
                Space.World
            );

            // プレイヤーの正面を移動方向に向ける
            transform.forward = moveDir;
        }
    }


    //最も近いターゲットを探す
    void FindTarget()
    {
        List<GameObject> targets = new List<GameObject>();
        targets.AddRange(GameObject.FindGameObjectsWithTag("Human"));
        targets.AddRange(GameObject.FindGameObjectsWithTag("HiddenHuman"));
        targets.AddRange(GameObject.FindGameObjectsWithTag("Trap"));

        GameObject nearest = null;
        float maxDistance = INTERACT_DISTANCE;

        foreach(var t in targets)
        {
            float distance = Vector3.Distance(transform.position, t.transform.position);

            if(distance < maxDistance) //距離が最大距離より近い場合
            {
                nearest = t; //最も近いオブジェクトを更新
                maxDistance = distance; //最大距離を更新
            }
        }
        currentTarget = nearest; //最も近いオブジェクトを現在のターゲットとして設定
    }

    public void WasFound(int life)
    {
        float freezeTime = 0.0f;

        if (life == 2)
        {
            freezeTime = 5.0f;
        }
        else if (life == 1)
        {
            freezeTime = 10.0f;
        }


        if (freezeTime > 0.0f)      
        {
            StartCoroutine(FreezeCoroutine(freezeTime));
            Invincible(freezeTime + INVINCIBLE_TIME);
        }
    }

    // 一定時間プレイヤーを硬直させるコルーチン
    private IEnumerator FreezeCoroutine(float duration)
    {
        isFreeze = true;
        yield return new WaitForSeconds(duration);
        isFreeze = false;
    }

    public void Invincible(float invincible_time)
    {
        if (invincible_time > 0.0f && !IsInvincible()) // 重複防止
        {
            StartCoroutine(InvincibleCoroutine(invincible_time));
        }
    }

    private IEnumerator InvincibleCoroutine(float time)
    {
        isInvincible = true;
        yield return new WaitForSeconds(time);
        isInvincible = false;
    }

    public bool IsInvincible()
    {
        return isInvincible;
    }

    //驚かせる処理
    public void Surprised()
    {
        // ターゲットが存在しない場合は処理を中断
        if (currentTarget == null)
        {
            return;
        }

        // プレイヤーと敵の距離を取得
        p2eDistance = Vector3.Distance(transform.position, currentTarget.transform.position);

        if (p2eDistance <= 3.0f)
        {
            // HumanAIを取得
            HumanAI human = currentTarget.GetComponent<HumanAI>();

            // 無敵状態なら処理を中断
            if (human != null && human.ReturnInvincible())
            {
                Debug.Log("もう驚かしている");
                return;
            }

            switch (currentTarget.tag)
            {
                case "Human":
                    Debug.Log("人間を驚かせた");
                    addScore = 100;
                    gameManager.GetCurrentScore(addScore);
                    break;

                case "HiddenHuman":
                    Debug.Log("隠れている人間を驚かせた");
                    addScore = 200;
                    currentTarget.GetComponent<HumanReaction>().GetTag(currentTarget.tag);
                    gameManager.GetCurrentScore(addScore);
                    break;

                case "Trap":
                    Debug.Log("トラップを起動した");
                    addScore = currentTarget.GetComponent<TrapManager>().TrapActivate(currentTarget.name);
                    gameManager.GetCurrentScore(addScore);
                    break;
            }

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