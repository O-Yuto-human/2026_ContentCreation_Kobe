
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerLookingController : MonoBehaviour
{
    //ーーー定数宣言ーーー
    // カメラ設定
    const float DISTANCE = 1.5f;
    //const float SENSITIVITY = 0.5f;

    //ーーー変数宣言ーーー
    [SerializeField] private Transform player;

    // カメラの壁衝突判定
    [SerializeField] private float cameraRadius = 0.2f;
    [SerializeField] private float collisionOffset = 0.1f;
    [SerializeField] private LayerMask collisionLayers;

    private float yRotation = 0.0f;

    [SerializeField] private float fixedPitch = 20.0f;

    private float cameraOffsetY = -0.5f;   //カメラの位置
    private float lookTargetY = -0.3f;     //カメラの注視点

    [SerializeField]float SENSITIVITY = 0.5f;   //デバッグ用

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
        Vector3 offset = rotation * new Vector3(
            0.0f,
            -0.7f,
            -DISTANCE
        );

        offset += Vector3.up * cameraOffsetY;

        // カメラの理想位置
        Vector3 desiredPosition = targetPosition + offset;

        // カメラまでの方向と距離
        Vector3 direction = desiredPosition - targetPosition;
        float distance = direction.magnitude;

        // 壁との衝突判定
        if (Physics.SphereCast(
            targetPosition,
            cameraRadius,
            direction.normalized,
            out RaycastHit hit,
            distance,
            collisionLayers,
            QueryTriggerInteraction.Ignore))
        {
            // 壁の手前にカメラを配置
            float hitDistance = Mathf.Max(
                0.05f,
                hit.distance - collisionOffset
            );

            transform.position = targetPosition
                + direction.normalized * hitDistance;
        }
        else
        {
            // 障害物がなければ通常位置
            transform.position = desiredPosition;
        }

        // カメラの注視点
        Vector3 lookTarget = player.position
            + Vector3.up * lookTargetY;

        transform.LookAt(lookTarget);
    }

}
