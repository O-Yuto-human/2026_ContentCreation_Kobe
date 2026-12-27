using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class ControllerManager : MonoBehaviour
{
    bool previousPlayGame = true;
    [SerializeField] GameObject errorPanel = null;

    void Update()
    {
        if (Gamepad.current == null)
        {
            if (previousPlayGame)
            {
                Debug.Log("コントローラーが接続されていません");
                errorPanel.gameObject.SetActive(true);
                Time.timeScale = 0;
                previousPlayGame = false;
            }
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                QuitGame();
            }
        }
        if (Gamepad.current != null && !previousPlayGame)
        {
            Time.timeScale = 1;
            errorPanel.gameObject.SetActive(false);
            previousPlayGame = true;
        }
    }

    public void QuitGame()
    {
        // アプリを終了
        Application.Quit();

        // Unityエディタ上でのテストプレイ時でも自動で停止させる
        #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }

}
