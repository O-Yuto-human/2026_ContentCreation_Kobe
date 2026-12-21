using UnityEngine;

public class Billboard : MonoBehaviour
{
    [SerializeField] Transform cameraTransform;
    [SerializeField] Transform target;

    [SerializeField] float height = 0.2f;
    [SerializeField] float offsetX = 0.5f;

    void LateUpdate()
    {
        transform.position = target.position + Vector3.up * height // 上方向単位ベクトル×0.2
                            + cameraTransform.right * offsetX;    // 右方向単位ベクトル×0.5

        transform.rotation = cameraTransform.rotation;
    }

    public void SettingEffects(Transform target_transform,Transform camera_object) // それぞれの位置、カメラを表示位置の基準に
    {
        target = target_transform;
        cameraTransform = camera_object;
    }
}