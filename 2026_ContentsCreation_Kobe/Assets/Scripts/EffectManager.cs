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


    // 最初に呼び出すときは、下二つ以降の関数を呼び出す
    // 引数として渡す値は、エフェクトを出したいオブジェクトのTransform
    // 呼び出し元で、変数としてreturnしたeffectの保存が必要
    // エフェクトを消したくなったら、二個目のHideEffect()を、引数(上記で保存したeffect)指定して呼び出せば消える
    GameObject ShowEffect(Transform target_transform, Sprite _sprite)
    {
        GameObject effect = Instantiate(effectPrefab, target_transform.position, Quaternion.identity); // PrefabなのでInstantiateが必要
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