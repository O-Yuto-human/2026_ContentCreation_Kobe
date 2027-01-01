
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.Video;

public class TitleManager : MonoBehaviour
{
    // ----- ボタンの種類 -----
    enum ButtonType
    {
        HELP,
        START,
        EXIT
    }

    ButtonType currentButton = ButtonType.START;

    // ----- UI関連 -----
    [SerializeField] RectTransform startButton;
    [SerializeField] RectTransform exitButton;
    [SerializeField] RectTransform helpButton;
    [SerializeField] RectTransform ghost;

    [SerializeField] RectTransform helpWindow;

    // ----- ヘルプ動画関連 -----
    [SerializeField] VideoPlayer videoPlayer;
    [SerializeField] VideoClip[] helpVideos;

    int currentVideoIndex = 0;

    // ヘルプ画面を開いているか
    bool isHelpOpen = false;

    // ----- 初期化 -----
    private void Start()
    {
        // タイトル画面を表示
        helpWindow.gameObject.SetActive(false);

        isHelpOpen = false;

        DisplayUI(currentButton);
    }

    // ----- 更新処理 -----
    private void Update()
    {
        if (Gamepad.current == null) return;

        // ヘルプ画面表示中
        if (isHelpOpen)
        {
            // Lトリガー：動画1
            if (Gamepad.current.leftTrigger.wasPressedThisFrame)
            {
                ChangeHelpVideo(0);
            }

            // Rトリガー：動画2
            if (Gamepad.current.rightTrigger.wasPressedThisFrame)
            {
                ChangeHelpVideo(1);
            }

            // ×ボタン：タイトル画面に戻る
            if (Gamepad.current.buttonSouth.wasPressedThisFrame)
            {
                CloseHelp();
            }

            return;
        }

        // ----- タイトル画面 -----

        // 左スティック左右で選択
        float stickX = Gamepad.current.leftStick.ReadValue().x;

        if (Gamepad.current.leftStick.left.wasPressedThisFrame)
        {
            int index = (int)currentButton;
            index--;

            if (index < 0) index = 0;

            currentButton = (ButtonType)index;
            DisplayUI(currentButton);
        }

        if (Gamepad.current.leftStick.right.wasPressedThisFrame)
        {
            int index = (int)currentButton;
            index++;

            if (index > 2) index = 2;

            currentButton = (ButtonType)index;
            DisplayUI(currentButton);
        }

        // Aボタン：決定
        if (Gamepad.current.buttonEast.wasPressedThisFrame)
        {
            SelectButton();
        }
    }

    // ----- 選択中のUI表示 -----
    void DisplayUI(ButtonType current_button)
    {
        RectTransform target = null;

        switch (current_button)
        {
            case ButtonType.START:
                target = startButton;
                break;

            case ButtonType.EXIT:
                target = exitButton;
                break;

            case ButtonType.HELP:
                target = helpButton;
                break;
        }

        if (target != null)
        {
            ghost.gameObject.SetActive(true);
            ghost.position = target.position;
        }
    }

    // ----- ボタン決定処理 -----
    void SelectButton()
    {
        switch (currentButton)
        {
            case ButtonType.START:
                Debug.Log("ゲーム開始");

                ScoreManager scoreManager = FindFirstObjectByType<ScoreManager>();

                if (scoreManager != null)
                {
                    scoreManager.ResetScore();
                }

                SceneManager.LoadScene("PlayScene");
                break;

            case ButtonType.EXIT:
                Debug.Log("ゲーム終了");

                Application.Quit();

#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#endif
                break;

            case ButtonType.HELP:
                Debug.Log("遊び方");
                ShowHelp();
                break;
        }
    }

    // ----- ヘルプ画面表示 -----
    private void ShowHelp()
    {
        isHelpOpen = true;

        helpWindow.gameObject.SetActive(true);

        ChangeHelpVideo(0);
    }

    // ----- ヘルプ画面を閉じる -----
    private void CloseHelp()
    {
        isHelpOpen = false;

        videoPlayer.Stop();

        helpWindow.gameObject.SetActive(false);

        DisplayUI(currentButton);
    }

    // ----- ヘルプ動画切り替え -----
    private void ChangeHelpVideo(int index)
    {
        if (helpVideos == null) return;
        if (index < 0 || index >= helpVideos.Length) return;
        if (helpVideos[index] == null) return;

        currentVideoIndex = index;

        videoPlayer.Stop();

        // 再生準備完了時の処理を登録
        videoPlayer.prepareCompleted -= OnVideoPrepared;
        videoPlayer.prepareCompleted += OnVideoPrepared;

        videoPlayer.clip = helpVideos[index];
        videoPlayer.isLooping = true;

        // 動画の準備を開始
        videoPlayer.Prepare();
    }

    private void OnVideoPrepared(VideoPlayer vp)
    {
        vp.prepareCompleted -= OnVideoPrepared;
        vp.Play();
    }
}
