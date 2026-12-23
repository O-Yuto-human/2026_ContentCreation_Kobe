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



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        EventSystem.current.SetSelectedGameObject(playButton.gameObject);
    }


    // Update is called once per frame
    void Update()
    {
        if (Gamepad.current == null)
            return;

        if (Gamepad.current.dpad.left.wasPressedThisFrame)
        {
            EventSystem.current.SetSelectedGameObject(playButton.gameObject);
        }

        if (Gamepad.current.dpad.right.wasPressedThisFrame)
        {
            EventSystem.current.SetSelectedGameObject(titleButton.gameObject);
        }

        if (Gamepad.current.buttonEast.wasPressedThisFrame)
        {
            ChangeScene();
        }

        UpdateButtonScale();
    }

    private void ChangeScene()
    {
        Button button = EventSystem.current.currentSelectedGameObject.GetComponent<Button>();

        if (button != null)
        {
            button.onClick.Invoke();
        }
    }

    private void UpdateButtonScale()
    {
        GameObject selected = EventSystem.current.currentSelectedGameObject;

        playButton.transform.localScale =
            selected == playButton.gameObject
            ? Vector3.one * 1.2f
            : Vector3.one;

        titleButton.transform.localScale =
            selected == titleButton.gameObject
            ? Vector3.one * 1.2f
            : Vector3.one;
    }

    public void LoadPlayScene()
    {
        SceneManager.LoadScene("PlayScene");
    }

    public void LoadTitleScene()
    {
        SceneManager.LoadScene("TitleScene");
    }

}