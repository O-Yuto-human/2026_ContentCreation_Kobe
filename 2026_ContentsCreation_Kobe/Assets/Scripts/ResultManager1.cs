using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class ResultManager1 : MonoBehaviour
{
    enum ButtonType
    {
        Title,
        Player,
    }

    ButtonType currentButton = ButtonType.Title;

    Vector2 dPad;
    [SerializeField] GameObject TitleButtonPrefab;
    [SerializeField] GameObject PlayerButtonPrefab;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
