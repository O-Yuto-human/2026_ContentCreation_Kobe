using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    int minutes = 0;
    int seconds = 0;
    int lifeCount = 3;

    [SerializeField] GameObject cameraObject = null;
    [SerializeField] PlayerController playerController = null;
    [SerializeField] PlayerLookingController playerLookingController = null;
    [SerializeField] ParentOutLook parentOutLook = null;
    [SerializeField] LifeUI lifeUI = null;
    [SerializeField] SEManager seManager = null;
    [SerializeField] TimerManager timerManager = null;

    SceneController sceneController;

    void Start()
    {
        sceneController = GetComponent<SceneController>();

        if (cameraObject == null)
        {
            Debug.Log("カメラオブジェクトが設定されていません");
            QuitGame();
        }
        if (Gamepad.current == null)
        {
            Debug.Log("コントローラーが接続されていません");
            QuitGame();
        }
    }

    void Update()
    {
        playerLookingController.PlayerLooking();

        (minutes, seconds) = timerManager.TimerCalc(); // タプルで二個値が返ってきた

        if (minutes <= 0 && seconds <= 0)
        {
            sceneController.ChangeScene();
        }
    }

    void QuitGame()
    {
        // アプリを終了
        Application.Quit();

        // Unityエディタ上でのテストプレイ時でも自動で停止させる
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }

    void OnEnable()
    {
        parentOutLook.OnPlayerFound += OnPlayerFound;
    }

    void OnDisable()
    {
        parentOutLook.OnPlayerFound -= OnPlayerFound;
    }

    // プレイヤーが見つかった時に呼び出す関数(複数参照するので、GameManager管理)
    void OnPlayerFound()
    {
        lifeCount--;
        if (lifeCount == 2 || lifeCount == 1)
        {
            playerController.WasFound(lifeCount);
        }
        if (lifeCount == 0)
        {
            sceneController.ChangeScene();
        }
        seManager.PlayDetected();
        lifeUI.Life(lifeCount);
    }
}
