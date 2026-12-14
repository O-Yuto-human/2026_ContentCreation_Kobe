using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class TitleManager : MonoBehaviour
{

    Vector2 dPad;
    [SerializeField] GameObject startButtonPrefab;
    [SerializeField] GameObject exitButtonPrefab;
    [SerializeField] GameObject helpButtonPrefab;

    private void Start()
    {
        DisplayUI();
    }

    private void Update()
    {
        if (Gamepad.current.dpad.up.wasPressedThisFrame)
        {

        }
        if(Gamepad.current.dpad.down.wasPressedThisFrame)

    }

    void DisplayUI()
    {
        Instantiate(startButtonPrefab, new Vector3(0, 0, 0), Quaternion.identity);
        Instantiate(exitButtonPrefab, new Vector3(1, 0, 0), Quaternion.identity);
        Instantiate(helpButtonPrefab, new Vector3(2, 0, 0), Quaternion.identity);
    }
}
