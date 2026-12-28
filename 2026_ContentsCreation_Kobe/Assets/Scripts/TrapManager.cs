
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class TrapManager : MonoBehaviour
{
    //ーー定数宣言ーーーー
    const float TRAP_COOLTIME = 10.0f; // クールタイム（秒）
    const int TRAP_SCORE = 300;


    //ーーー変数宣言ーーー
    private int addScore = 0;   //追加するスコア
    bool isCoolingDown = false; // クールタイム中かどうか

    float effectiveRange = 0.0f; // 効果範囲

    bool isLightdownOn = true;
    [SerializeField] GameObject lightdownOn;
    [SerializeField] GameObject lightdownOff;

    GameObject effect;

    //ーーー参照型変数宣言ーーー
    EffectManager effectManager;
    [SerializeField] SEManager soundManager; 

    private void Start()
    {
        effectManager = GameObject.Find("EffectManager").GetComponent<EffectManager>();

        SetLightSwitch(isLightdownOn);
    }

    // トラップを発動する
    public int TrapActivate(string trap_type)
    {
        if (isCoolingDown)
        {
            Debug.Log("トラップは現在クールタイム中です");
            return 0;
        }

        // トラップの種類に応じて処理を分岐
        switch (trap_type)
        {
            case "Phone":
                Debug.Log("電話を鳴らした");
                effectiveRange = 3.5f;
                PhoneActivate();
                break;

            case "LightDown":
                Debug.Log("照明を消した");
                effectiveRange = 2.5f;
                LightDownActivate();
                break;

            case "Coutellerie":
                Debug.Log("カトラリーを動かした");
                effectiveRange = 3.0f;
                CoutrellerieActivate();
                break;
        }

        // ターゲットを格納するリスト
        List<GameObject> targets = new List<GameObject>();

        targets.AddRange(GameObject.FindGameObjectsWithTag("Human"));
        targets.AddRange(GameObject.FindGameObjectsWithTag("HiddenHuman"));

        // トラップの効果を受ける人間
        List<GameObject> affectedHumans = new List<GameObject>();

        foreach (GameObject target in targets)
        {
            // 対象との距離を取得
            float distance = Vector3.Distance(
                transform.position,
                target.transform.position
            );

            // HumanAIを取得
            HumanAI humanAI = target.GetComponent<HumanAI>();

            // 効果範囲内かつ透明化していない場合
            if (distance <= effectiveRange &&
                humanAI != null &&
                humanAI.ReturnInvincible() == false)
            {
                affectedHumans.Add(target);
            }
        }

        // 効果を受けた人間に処理を実行
        foreach (GameObject target in affectedHumans)
        {
            HumanReaction humanReaction =
                target.GetComponent<HumanReaction>();

            if (humanReaction != null)
            {
                humanReaction.GetTag(target.tag);
            }

            HumanAI humanAI = target.GetComponent<HumanAI>();

            if (humanAI != null)
            {
                humanAI.Flee();
            }
        }

        // クールタイムを開始
        StartCoroutine(CooltimeRoutine(trap_type));

        // 対象人数に応じてスコアを加算
        addScore = TRAP_SCORE * affectedHumans.Count;

        return addScore;
    }

    // クールタイムを管理するコルーチン
    private IEnumerator CooltimeRoutine(string trapType)
    {
        isCoolingDown = true;

        yield return new WaitForSeconds(TRAP_COOLTIME);

        // LightDownの場合、クールタイム終了時にONへ戻す
        if (trapType == "LightDown")
        {
            SetLightSwitch(true);
        }

        isCoolingDown = false;
    }

    //ーーーー各トラップの関数ーーーー
    private void PhoneActivate()
    {
        soundManager.PlayEvent1();
        StartCoroutine(PhoneActivateCoroutine());
    }

    private void LightDownActivate()
    {
        soundManager.PlayEvent2();
        SetLightSwitch(false);  // スイッチをOFFにする
    }

    private void CoutrellerieActivate()
    {
        soundManager.PlayEvent3();
    }


    //ーーーー各トラップのコルーチンーーー
    private IEnumerator PhoneActivateCoroutine()
    {
        // 電話のエフェクトを表示
        effect = effectManager.ShowLandline(transform);

        // 3秒間待機
        yield return new WaitForSeconds(3.0f);

        // エフェクトを削除
        if (effect != null)
        {
            effectManager.HideEffect(effect);
            effect = null;
        }
    }

    //スイッチのON/OFF切り替え
    private void SetLightSwitch(bool isOn)
    {
        isLightdownOn = isOn;

        lightdownOn.SetActive(isOn);
        lightdownOff.SetActive(!isOn);
    }
}
