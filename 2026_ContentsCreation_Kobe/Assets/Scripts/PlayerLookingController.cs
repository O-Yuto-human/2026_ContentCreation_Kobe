
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerLookingController : MonoBehaviour
{
    [SerializeField] private Transform player;

    // カメラ設定
    const float DISTANCE = 1.5f;
    //const float SENSITIVITY = 0.5f;

    private float yRotation = 0.0f;

    [SerializeField] private float fixedPitch = 20.0f;

    private float cameraOffsetY = -0.5f;   //カメラの位置
    private float lookTargetY = -0.3f;     //カメラの注視点

    [SerializeField]float SENSITIVITY = 0.5f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void LateUpdate()
    {
        PlayerLooking();
    }

    public void PlayerLooking()
    {
        if (player == null) return;

        float inputX = 0f;

        // ゲームパッドの入力
        if (Gamepad.current != null)
        {
            Vector2 stickDelta = Gamepad.current.rightStick.ReadValue();

            inputX += stickDelta.x * SENSITIVITY * 2.0f;

            // 左トリガーでプレイヤーの向きにカメラを合わせる
            if (Gamepad.current.leftTrigger.wasPressedThisFrame)
            {
                yRotation = player.eulerAngles.y;
            }
        }

        yRotation += inputX;

        // カメラの回転
        Quaternion rotation = Quaternion.Euler(
            fixedPitch,
            yRotation,
            0.0f
        );

        // カメラの基準位置
        Vector3 targetPosition = player.position + Vector3.up * 0.5f;

        // カメラのオフセット
        Vector3 offset = rotation * new Vector3(0.0f, -0.7f, -DISTANCE);

        // カメラ本体の高さを調整
        offset += Vector3.up * cameraOffsetY;

        // カメラの位置を更新
        transform.position = targetPosition + offset;

        // カメラの注視点を設定
        Vector3 lookTarget = player.position + Vector3.up * lookTargetY;

        transform.LookAt(lookTarget);
    }
}
