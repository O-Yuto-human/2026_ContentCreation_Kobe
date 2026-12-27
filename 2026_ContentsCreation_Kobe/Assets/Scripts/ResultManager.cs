using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEditor;

public class ResultManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Button playButton;
    [SerializeField] private Button titleButton;

    private float timer;
    private bool canChangeScene = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {

        EventSystem.current.SetSelectedGameObject(null);

        playButton.gameObject.SetActive(false);
        titleButton.gameObject.SetActive(false);
    }


    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= 4f && !canChangeScene)
        {
            canChangeScene = true;

            playButton.gameObject.SetActive(true);
            titleButton.gameObject.SetActive(true);

            EventSystem.current.SetSelectedGameObject(playButton.gameObject);
        }

        // ボタンの見た目は毎フレーム更新
        UpdateButtonState();

        // ここから先だけゲームパッド入力を処理
        if (Gamepad.current == null)
            return;

        if (canChangeScene)
        {
            if (Gamepad.current.dpad.left.wasPressedThisFrame)
                EventSystem.current.SetSelectedGameObject(playButton.gameObject);

            if (Gamepad.current.dpad.right.wasPressedThisFrame)
                EventSystem.current.SetSelectedGameObject(titleButton.gameObject);

            if (Gamepad.current.buttonEast.wasPressedThisFrame)
                ChangeScene();
        }
    }

    private void ChangeScene()
    {
        
        Button button = EventSystem.current.currentSelectedGameObject.GetComponent<Button>();

        if (button != null)
        {
            button.onClick.Invoke();
        }
    }

    private void UpdateButtonState()
    {
        

        GameObject selected = EventSystem.current.currentSelectedGameObject;

        // 拡大
        playButton.transform.localScale =
            selected == playButton.gameObject ? Vector3.one * 1.2f : Vector3.one;

        titleButton.transform.localScale =
            selected == titleButton.gameObject ? Vector3.one * 1.2f : Vector3.one;
    }

    public void LoadPlayScene()
    {
        ScoreManager scoreManager = FindFirstObjectByType<ScoreManager>();

        if (scoreManager != null)
        {
            scoreManager.ResetScore();
        }
        SceneManager.LoadScene("PlayScene");
    }

    public void LoadTitleScene()
    {
        SceneManager.LoadScene("TitleScene");
    }

}