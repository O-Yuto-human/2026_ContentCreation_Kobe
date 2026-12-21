using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ResultManager : MonoBehaviour
{
    public enum ButtonType
    {
        Game,
        Title,
    }

   

    Vector2 dPad;
    [SerializeField] GameObject gameSelectPrefab;
    [SerializeField] GameObject titleSelectPrefab;

    private GameObject currentPrefab;
    private ButtonType currentButton = ButtonType.Game;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        
    }


    // Update is called once per frame
    void Update()
    {
        if (Gamepad.current == null)
            return;

        if (Gamepad.current.dpad.left.wasPressedThisFrame)
        {
            currentButton = ButtonType.Game;
            MovingUI(currentButton);
        }

        if (Gamepad.current.dpad.right.wasPressedThisFrame)
        {
            currentButton = ButtonType.Title;
            MovingUI(currentButton);
        }

        if (Gamepad.current.buttonEast.wasPressedThisFrame)
        {
            ChangeScene();
        }
    }

    void MovingUI(ButtonType button)
    {
        if (currentPrefab != null)
        {
            Destroy(currentPrefab);
        }

        switch (button)
        {
            case ButtonType.Game:
                currentPrefab = Instantiate(gameSelectPrefab, new Vector3(1, -1, -1), Quaternion.identity);
                break;

            case ButtonType.Title:
                currentPrefab = Instantiate(titleSelectPrefab, new Vector3(-1, -1, -1), Quaternion.identity);
                break;
        }

    }

    void ChangeScene()
    {
        switch (currentButton)
        {
            case ButtonType.Game:
                SceneManager.LoadScene("PlayScene");
                Debug.Log("ゲーム画面へ");
                break;

            case ButtonType.Title:
                SceneManager.LoadScene("TitleScene");
                Debug.Log("タイトル画面へ");
                break;

        }

    }
}

    

