using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    int lifeCount = 3;

    [SerializeField] GameObject cameraObject = null;
    [SerializeField] PlayerController playerController = null;
    [SerializeField] PlayerLookingController playerLookingController = null;
    [SerializeField] ParentOutLook parentOutLook = null;
    [SerializeField] LifeUI lifeUI = null;
    [SerializeField] SEManager seManager = null;
    [SerializeField] TimerManager timerManager = null;
    [SerializeField] ControllerManager controllerManager = null;

    SceneController sceneController;

    void Start()
    {
        sceneController = GetComponent<SceneController>();
        ScoreManager scoreManager = FindFirstObjectByType<ScoreManager>();

        if (scoreManager != null)
        {
            scoreManager.ResetScore();
        }
        if (cameraObject == null)
        {
            Debug.Log("カメラオブジェクトが設定されていません");
            controllerManager.QuitGame();
        }
    }

    // イベントへの関数登録
    void OnEnable()
    {
        parentOutLook.OnPlayerFound += OnPlayerFound;
        timerManager.OnTimeUp += OnTimeUp;
    }

    // 登録削除
    void OnDisable()
    {
        parentOutLook.OnPlayerFound -= OnPlayerFound;
        timerManager.OnTimeUp -= OnTimeUp;
    }

    // プレイヤーが見つかった時に呼び出す関数(複数参照するので、GameManager管理)
    void OnPlayerFound()
    {
        lifeCount--;
        if (lifeCount > 0)
        {
            playerController.WasFound(lifeCount);
        }
        else
        {
            sceneController.ChangeScene();
        }
        seManager.PlayDetected();
        lifeUI.Life(lifeCount);
    }

    void OnTimeUp()
    {
        sceneController.ChangeScene();
    }
}
