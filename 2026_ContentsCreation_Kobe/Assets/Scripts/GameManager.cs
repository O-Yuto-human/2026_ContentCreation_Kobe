using System;
using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    int minutes = 0;
    int seconds = 0;
    int life = 3;
    int totalScore = 0;
    int num = 0;
    bool isSpawned; // テスト用
    bool[] isInvincible = { false };

    [SerializeField] GameObject cameraObject = null;
    [SerializeField] PlayerController playerController = null;
    [SerializeField] PlayerLookingController playerLookingController = null;
    [SerializeField] ScoreUI scoreUI = null;
    [SerializeField] ParentOutLook parentOutLook = null;
    [SerializeField] NavMeshRoute navMeshRoute = null;
    [SerializeField] LifeUI lifeUI = null;
    [SerializeField] SEManager seManager = null;
    [SerializeField] TimerManager timerManager = null;

    SpawnSystem spawnSystem;
    SceneController sceneController;


    private void Start()
    {
        spawnSystem = GetComponent<SpawnSystem>();
        parentOutLook.OnPlayerFound += OnPlayerFound; // 関数そのものの登録
        lifeUI.Life(life);
        scoreUI.UpdateCount(totalScore);
        if (cameraObject == null)
        {
            Debug.Log("カメラオブジェクトが設定されていません");
            QuitGame();
        }
        /*if (Gamepad.current == null)
        {
            Debug.Log("コントローラーが接続されていません");
            QuitGame();
        }*/

    }


    private void Update()
    {
        playerLookingController.PlayerLooking();
        navMeshRoute.ParentMove();
        parentOutLook.CheckSight();

        if (isSpawned == false)
        {
            spawnSystem.FirstSpawn();
            isSpawned = true;
        }


        (minutes, seconds) = timerManager.TimerCalc(); // タプルで二個値が返ってきた

        if (minutes <= 0 && seconds <= 0)
        {
            sceneController.ChangeScene();
        }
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

}
