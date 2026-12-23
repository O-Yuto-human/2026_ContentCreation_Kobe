using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class SpawnSystem : MonoBehaviour
{
    int[] spawnNum;
    int peopleNum = 6;
    int normalHumanNum = 4;
    bool[] isUsed4H;
    bool[] isUsed4HH;

    [SerializeField] Transform[] spawnPos4H;
    [SerializeField] Transform[] spawnPos4HH;
    [SerializeField] Transform[] respawnPos;
    [SerializeField] GameObject humanPrefab;
    [SerializeField] GameObject hiddenHumanPrefab;

    [SerializeField] Transform[] destinations;
    [SerializeField] Transform[] exitPoints;
    [SerializeField] SEManager seManager;
    [SerializeField] PlayerController playerController;
    [SerializeField] EffectManager effectManager;

    // 人間をキーにして、スポーン地点の番号を保存できる連想配列
    // キーの型、値の型
    Dictionary<HumanAI, int> hiddenSpawnIndices = new Dictionary<HumanAI, int>();

    void Start()
    {
        isUsed4H = new bool[spawnPos4H.Length];
        isUsed4HH = new bool[spawnPos4HH.Length];
        spawnNum = new int[peopleNum];
        FirstSpawn();
    }

    public void FirstSpawn()
    {
        for (int i = 0; i < spawnNum.Length; i++)
        {
            GameObject obj;

            if (i < normalHumanNum)
            {
                do
                {
                    spawnNum[i] = Random.Range(0, spawnPos4H.Length);
                }
                while (isUsed4H[spawnNum[i]] == true); // falseのところに値が入れれるまで繰り返す
                isUsed4H[spawnNum[i]] = true;
                obj = Instantiate(humanPrefab, spawnPos4H[spawnNum[i]].position, Quaternion.identity);
            }
            else
            {
                do
                {
                    spawnNum[i] = Random.Range(0, spawnPos4HH.Length);
                }
                while (isUsed4HH[spawnNum[i]] == true);
                isUsed4HH[spawnNum[i]] = true;
                obj = Instantiate(hiddenHumanPrefab, spawnPos4HH[spawnNum[i]].position, Quaternion.identity);
            }
            HumanAI humanAI = obj.GetComponent<HumanAI>();

            if (i >= normalHumanNum)
            {
                hiddenSpawnIndices[humanAI] = spawnNum[i];
            }
            humanAI.Initialize(destinations, exitPoints, seManager, playerController, effectManager,this);
        }
    }

    public void Respawn(HumanAI _human)
    {
        StartCoroutine(RespawnCoroutine(_human));
    }

    private IEnumerator RespawnCoroutine(HumanAI _human)
    {
        if (_human.CompareTag("HiddenHuman"))
        {
            int index = hiddenSpawnIndices[_human];

            isUsed4HH[index] = false;
        }

        _human.gameObject.SetActive(false);

        yield return new WaitForSeconds(3.0f);

        if (_human.CompareTag("Human"))
        {
            _human.transform.position =
                respawnPos[Random.Range(0, respawnPos.Length)].position;
        }
        else if (_human.CompareTag("HiddenHuman"))
        {
            int index;

            do
            {
                index = Random.Range(0, spawnPos4HH.Length);
            }
            while (isUsed4HH[index]);

            // 新しい地点を使用中に
            isUsed4HH[index] = true;

            // 使用地点の情報を更新
            hiddenSpawnIndices[_human] = index;

            _human.transform.position = spawnPos4HH[index].position;
        }
        _human.gameObject.SetActive(true);
        _human.ResetState();
    }
}
