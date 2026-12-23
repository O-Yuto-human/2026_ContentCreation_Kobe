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
    [SerializeField] GameObject startButtonPrefab;
    [SerializeField] GameObject exitButtonPrefab;
    [SerializeField] GameObject helpButtonPrefab;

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
        // 前のPrefabを削除
        if (currentPrefab != null)
        {
            Destroy(currentPrefab);
        }

        switch (current_button)
        {
            case ButtonType.START:
                currentPrefab = Instantiate(startButtonPrefab,new Vector3(0, -1, -1),Quaternion.identity);
                break;

            case ButtonType.HELP:
                currentPrefab = Instantiate(helpButtonPrefab,new Vector3(-1, -1, -1),Quaternion.identity);
                break;

            case ButtonType.EXIT:
                currentPrefab = Instantiate(exitButtonPrefab,new Vector3(1, -1, -1),Quaternion.identity);
                break;
        }
    }

    void SelectButton()
    {
        switch (currentButton)
        {
            case ButtonType.START:
                Debug.Log("ゲーム開始");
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
