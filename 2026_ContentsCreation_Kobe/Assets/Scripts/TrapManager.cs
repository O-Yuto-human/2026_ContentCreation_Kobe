using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrapManager : MonoBehaviour
{
    const float TRAP_COOLTIME = 10.0f; // クールタイム（秒）
    const float EFFECTIVE_RANGE = 5.0f;     //効果範囲
    const int TRAP_SCORE = 300;


    private int addScore = 0;

    bool isCoolingDown = false; // クールタイム中かどうかのフラグ

    void Start()
    {
        GameObject playerObject = null;
    }

    // トラップを発動する関数
    public int TrapActivate(string trap_type)
    {
        if (isCoolingDown)
        {
            Debug.Log("トラップは現在クールタイム中です");
            return 0; // スコア加算なし
        }

        switch(trap_type)   //トラップの種類に応じて処理を分岐
        {  
            case "Phone":
                Debug.Log("電話を鳴らした");
                break;
            case "LightDown":
                Debug.Log("照明を消した");
                break;
            case "Coutellerie":
                Debug.Log("カトラリーを動かした");
                break;
        }

        List<GameObject> targets = new List<GameObject>();  // ターゲットを格納するリスト
        targets.AddRange(GameObject.FindGameObjectsWithTag("Human"));   // Humanタグのオブジェクトをリストに追加

        List<GameObject> affectedHumans = new List<GameObject>();   // 範囲内にいた人間を格納するリスト

        foreach (GameObject target in targets)
        {
            float distance = Vector3.Distance(transform.position, target.transform.position);
            if (distance <= EFFECTIVE_RANGE)
            {
                affectedHumans.Add(target);
            }
            
        }

        foreach (GameObject target in affectedHumans)
        {
            HumanReaction humanReaction = target.GetComponent<HumanReaction>();
            
            if (humanReaction != null)
            {
                humanReaction.GetTag(target.tag);
            }

            HumanAI humanAI = target.GetComponent<HumanAI>();
            if (humanAI != null) {
                humanAI.Flee();
            }
        }

        // クールタイムを開始
        StartCoroutine(CooltimeRoutine());
        addScore = TRAP_SCORE *affectedHumans.Count;
        return addScore;
    }

    // クールタイムを管理するコルーチン
    private IEnumerator CooltimeRoutine()
    {
        isCoolingDown = true;

        // クールタイム時間待機
        yield return new WaitForSeconds(TRAP_COOLTIME);

        isCoolingDown = false;
    }
}