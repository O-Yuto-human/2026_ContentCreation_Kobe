using System;
using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    enum HumanStates
    {
        Hidden,
        Patrol,
        Flee,
        Escaped
    }

    HumanStates[] humanStates;

    int minutes = 0;
    int seconds = 0;
    int life = 3;
    int totalScore = 0;
    int num = 0;
    float[] respawnTime;
    bool[] isFleeing;
    bool[] isPatrolling;
    bool isSpawned; // テスト用
    bool[] isDespawned;
    bool[] isInvincible = { false };

    [SerializeField] HumanAI[] humanAI = null;
    [SerializeField] GameObject cameraObject = null;
    [SerializeField] PlayerController playerController = null;
    [SerializeField] PlayerLookingController playerLookingController = null;
    [SerializeField] TimerUI timerUI = null;
    [SerializeField] ScoreUI scoreUI = null;
    [SerializeField] ParentOutLook parentOutLook = null;
    [SerializeField] NavMeshRoute navMeshRoute = null;
    [SerializeField] LifeUI lifeUI = null;
    [SerializeField] SEManager seManager = null;

    TimerManager timerManager;
    SpawnSystem spawnSystem;
    SceneController sceneController;

    AudioSource[] source;


    private void Start()
    {
        spawnSystem = GetComponent<SpawnSystem>();
        timerManager = GetComponent<TimerManager>();
        humanStates = new HumanStates[humanAI.Length];
        isFleeing = new bool[humanAI.Length];
        isPatrolling = new bool[humanAI.Length];
        respawnTime = new float[humanAI.Length];
        isDespawned = new bool[humanAI.Length];
        parentOutLook.OnPlayerFound += OnPlayerFound; // 関数そのものの登録
        lifeUI.Life(life);
        scoreUI.UpdateCount(totalScore);
        source = new AudioSource[humanAI.Length];
        /*if (cameraObject == null)
        {
            Debug.Log("カメラオブジェクトが設定されていません");
            QuitGame();
        }
        if (Gamepad.current == null)
        {
            Debug.Log("コントローラーが接続されていません");
            QuitGame();
        }*/

        for (int i = 0; i < humanAI.Length; i++)
        {
            source[i] = humanAI[i].GetComponent<AudioSource>();

            if (humanAI[i].CompareTag("Human"))
            {
                humanStates[i] = HumanStates.Patrol;
            }
            else if (humanAI[i].CompareTag("HiddenHuman"))
            {
                humanStates[i] = HumanStates.Hidden;
            }
            // 無敵かどうかの情報を持たせる
        }
    }


    private void Update()
    {
        playerController.PlayerMovement();
        playerLookingController.PlayerLooking();
        navMeshRoute.ParentMove();
        parentOutLook.CheckSight();

        if (isSpawned == false)
        {
            spawnSystem.FirstSpawn();
            isSpawned = true;
        }

        for (int i = 0; i < humanAI.Length; i++)
        {
            switch (humanStates[i])
            {
                case HumanStates.Hidden:
                    seManager.PlayHiddenHuman(source[i]);

                    if (humanAI[i].gameObject == playerController.GetTargetHuman())
                    {
                        humanStates[i] = HumanStates.Flee;
                        playerController.ResetTargetHuman();
                        humanAI[i].ChangeInvincibleMode();
                    }
                    break;

                case HumanStates.Patrol:
                    seManager.PlayWalkHuman(source[i]);

                    if (!isPatrolling[i] && humanAI[i].HumanMoveSystem() != -1)
                    {
                        StartCoroutine(PatrolRoutine(i));
                        isPatrolling[i] = true;
                    }                        
                    if (humanAI[i].gameObject == playerController.GetTargetHuman())
                    {
                        humanStates[i] = HumanStates.Flee;
                        playerController.ResetTargetHuman();
                        humanAI[i].ChangeInvincibleMode();
                        humanStates[i] = HumanStates.Flee;
                    }
                    break;

                case HumanStates.Flee:
                    if (!isFleeing[i])
                    {
                        seManager.PlayHumanReaction(source[i]);
                        humanAI[i].StartCoroutine(humanAI[i].FleeCoroutine()); // コルーチンを含んだ逃走処理開始
                        isFleeing[i] = true;
                        seManager.PlayEscapeHuman(source[i]);
                    }
                    if (humanAI[i].IsEscaped())
                    {
                        isFleeing[i] = false;
                        humanStates[i] = HumanStates.Escaped;
                    }
                    break;

                case HumanStates.Escaped:
                    if (isDespawned[i] == true)
                    {
                        humanAI[i].gameObject.SetActive(false);
                        respawnTime[i] = spawnSystem.RespawnTimer(i);

                        if (respawnTime[i] <= 0)
                        { 
                            spawnSystem.Respawn(i);
                            humanAI[i].ChangeInvincibleMode();
                            humanAI[i].gameObject.SetActive(true);
                            isDespawned[i] = false;

                            if (humanAI[i].CompareTag("Human"))
                            {
                                humanAI[i].SetRandomDestination(); // 再度目的地設定し、コルーチンの影響を無効に
                                humanStates[i] = HumanStates.Patrol;
                            }
                            else if (humanAI[i].CompareTag("HiddenHuman"))
                            {
                                humanStates[i] = HumanStates.Hidden;
                            }
                        }
                    }
                    else
                    {
                        isDespawned[i] = true;
                    }
                    break;
            }
        }

        (minutes, seconds) = timerManager.TimerCalc(); // タプルで二個値が返ってきた

        if (minutes <= 0 && seconds <= 0)
        {
            sceneController.ChangeScene();
        }
        timerUI.Timer(minutes,seconds);
    }

    // HumanAI.csで設定したコルーチンを受け取って、終わったかチェック

    private IEnumerator PatrolRoutine(int _index)
    {
        yield return StartCoroutine(humanAI[_index].PatrolCoroutine());

        isPatrolling[_index] = false;
    }

    private void QuitGame()
    {
        // アプリを終了
        Application.Quit();

        // Unityエディタ上でのテストプレイ時でも自動で停止させる
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }

    // プレイヤーが見つかった時に呼び出す関数
    private void OnPlayerFound(int life_count)
    {
        if (life_count == 2 || life_count == 1)
        {
            playerController.WasFound(life_count);
            /* int count = 0;
             * count = playerController.WasFound(life_count);
             * 竹倉が作った関数IsInvincible(count)
             * 
             */
        }
        if (life_count == 0)
        {
            sceneController.ChangeScene();
        }
        seManager.PlayDetected();
        life--;
        lifeUI.Life(life);
    }

    public void GetCurrentScore(int add_score)
    {
        totalScore += add_score;
        scoreUI.UpdateCount(totalScore);
    }

    public bool IsInvincible()
    {
        return isInvincible[num];
    }

    public int InvincibleNum()
    {
        return num;
    }

    public void Flee(GameObject target) // トラップ用
    {
        for (int i = 0; i < humanAI.Length; i++)
        {
            if (humanAI[i].gameObject == target)
            {
                if (humanStates[i] == HumanStates.Patrol || humanStates[i] == HumanStates.Hidden)
                {
                    humanStates[i] = HumanStates.Flee;
                    humanAI[i].ChangeInvincibleMode();
                }
                return;
            }
        }
    }
}
