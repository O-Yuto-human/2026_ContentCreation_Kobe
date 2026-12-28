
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

    // ----- 初期化 -----
    private void Start()
    {
        DisplayUI(currentButton);

        // ヘルプ画面は最初は非表示
        //helpWindow.gameObject.SetActive(false);
    }

    // ----- 更新処理 -----
    private void Update()
    {
        if (Gamepad.current == null) return;

        // 左選択
        if (Gamepad.current.dpad.left.wasPressedThisFrame)
        {
            int index = (int)currentButton;
            index--;

            if (index < 0) index = 0;

            currentButton = (ButtonType)index;
            DisplayUI(currentButton);
        }

        // 右選択
        if (Gamepad.current.dpad.right.wasPressedThisFrame)
        {
            int index = (int)currentButton;
            index++;

            if (index > 2) index = 2;

            currentButton = (ButtonType)index;
            DisplayUI(currentButton);
        }

        // 決定
        if (Gamepad.current.bButton.wasPressedThisFrame)
        {
            SelectButton();
        }

        // ヘルプ画面が表示されているときだけ動画を切り替える
        //if (helpWindow.gameObject.activeSelf)
        //{
        //    if (Gamepad.current.leftTrigger.wasPressedThisFrame)
        //    {
        //        ChangeHelpVideo(0);
        //    }
        //    else if (Gamepad.current.rightTrigger.wasPressedThisFrame)
        //    {
        //        ChangeHelpVideo(1);
        //    }
        //}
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

                ScoreManager scoreManager =
                    FindFirstObjectByType<ScoreManager>();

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

                //ShowHelp();
                break;
        }
    }

    // ----- ヘルプ画面表示 -----
    /*private void ShowHelp()
    {
        helpWindow.gameObject.SetActive(true);

        // 最初は動画1を再生
        ChangeHelpVideo(0);
    }

    // ----- ヘルプ動画切り替え -----
    private void ChangeHelpVideo(int index)
    {
        if (index < 0 || index >= helpVideos.Length) return;

        currentVideoIndex = index;

        videoPlayer.Stop();

        videoPlayer.clip = helpVideos[currentVideoIndex];

        videoPlayer.isLooping = true;

        videoPlayer.Play();
    }*/
}
