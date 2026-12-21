using UnityEngine;

public class EffectManager : MonoBehaviour
{
    [SerializeField] Sprite panicked = null;
    [SerializeField] Sprite surprised = null;
    [SerializeField] Sprite angry = null;
    [SerializeField] Sprite parentFoundOut = null;
    [SerializeField] Sprite parentFoundOutDown = null;
    [SerializeField] Sprite landline = null;
    [SerializeField] GameObject effectPrefab = null;
    [SerializeField] Transform cameraObject = null;

    GameObject ShowEffect(Transform target_transform, Sprite _sprite)
    {
        GameObject effect = Instantiate(effectPrefab, target_transform.position, Quaternion.identity); // Prefab‚È‚Ì‚ÅInstantiate‚ª•K—v
        SpriteRenderer renderer = effect.GetComponent<SpriteRenderer>();
        Billboard billboard = renderer.GetComponent<Billboard>();
        renderer.sprite = _sprite;
        billboard.SettingEffects(target_transform, cameraObject);
        return effect;
    }

    public void HideEffect(GameObject _effect)
    {
        Destroy(_effect);
    }

    public GameObject ShowPanicked(Transform target_transform)
    {
        return ShowEffect(target_transform, panicked);
    }

    public GameObject ShowSurprised(Transform target_transform)
    {
        return ShowEffect(target_transform, surprised);
    }

    public GameObject ShowAngry(Transform target_transform)
    {
        return ShowEffect(target_transform, angry);
    }

    public GameObject ShowParentFoundOut(Transform target_transform)
    {
        return ShowEffect(target_transform, parentFoundOut);
    }

    public GameObject ShowParentOutFoundDown(Transform target_transform)
    {
        return ShowEffect(target_transform, parentFoundOutDown);
    }

    public GameObject ShowLandline(Transform target_transform)
    {
        return ShowEffect(target_transform, landline);
    }
}