using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class TitleManager : MonoBehaviour
{
    enum ButtonType
    {
        HELP,
        START,
        EXIT,
    }

    ButtonType currentButton = ButtonType.START;

    Vector2 dPad;
    [SerializeField] RectTransform startButton;
    [SerializeField] RectTransform exitButton;
    [SerializeField] RectTransform helpButton;

    [SerializeField] RectTransform ghost;

    GameObject currentPrefab = null;

    private void Start()
    {
        DisplayUI(currentButton);
    }

    private void Update()
    {
        if (Gamepad.current == null) return;

        if (Gamepad.current.dpad.left.wasPressedThisFrame)
        {
            int index = (int)currentButton;

            index--;

            if (index < 0)
            {
                index = 0;
            }

            currentButton = (ButtonType)index;

            DisplayUI(currentButton);
        }
        if (Gamepad.current.dpad.right.wasPressedThisFrame)
        {
            int index = (int)currentButton;

            index++;

            if (index > 2)
            {
                index = 2;
            }

            currentButton = (ButtonType)index;

            DisplayUI(currentButton);
        }

        if (Gamepad.current.bButton.wasPressedThisFrame)
        {
            SelectButton();
        }
    }

    void DisplayUI(ButtonType current_button)
    {
        RectTransform target = null;

        switch (current_button)
        {
            case ButtonType.START:
                target = startButton;
                break;

            case ButtonType.HELP:
                target = helpButton;
                break;

            case ButtonType.EXIT:
                target = exitButton;
                break;
        }

        if (target != null)
        {
            ghost.gameObject.SetActive(true);

            // 選択中のボタンの位置におばけを移動
            ghost.position = target.position;
        }
    }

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
                Application.Quit();

                // Unityエディタ上でのテストプレイ時でも自動で停止させる
                #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#endif
                break;

            case ButtonType.HELP:
                Debug.Log("遊び方");
                break;
        }
    }
}
