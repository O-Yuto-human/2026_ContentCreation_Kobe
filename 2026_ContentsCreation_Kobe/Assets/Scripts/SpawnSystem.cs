using UnityEngine;

public class SpawnSystem : MonoBehaviour
{
    int[] spawnNum;
    int peopleNum = 6;
    float respawnTimer;
    bool[] isUsed4H;
    bool[] isUsed4HH;

    [SerializeField] Transform[] spawnPos4H;
    [SerializeField] Transform[] spawnPos4HH;
    [SerializeField] Transform[] respawnPos;
    [SerializeField] GameObject[] human;

    private void Start()
    {
        isUsed4H = new bool[spawnPos4H.Length];
        isUsed4HH = new bool[spawnPos4HH.Length];
        spawnNum = new int[peopleNum];;
        for (int i = 0; i < peopleNum; i++)
        {
            respawnTimer = 3.0f;
        }
    }

    public void FirstSpawn()
    {
        for (int i = 0; i < spawnNum.Length; i++)
        {
            if (human[i].CompareTag("Human"))
            {
                do
                {
                    spawnNum[i] = Random.Range(0, spawnPos4H.Length);
                }
                while (isUsed4H[spawnNum[i]] == true); // falseのところに値が入れれるまで繰り返す
                isUsed4H[spawnNum[i]] = true;
                human[i].transform.position = spawnPos4H[spawnNum[i]].position; // 位置更新
            }
            else if (human[i].CompareTag("HiddenHuman"))
            {
                do
                {
                    spawnNum[i] = Random.Range(0, spawnPos4HH.Length);
                }
                while (isUsed4HH[spawnNum[i]] == true);
                isUsed4HH[spawnNum[i]] = true;
                human[i].transform.position = spawnPos4HH[spawnNum[i]].position;
            }
        }
    }

    public float RespawnTimer()
    {
        respawnTimer -= Time.deltaTime;
        return respawnTimer;
    }

    public void Respawn()
    {
        for (int i = 0; i < human.Length; i++)
        {
            if (human[i].CompareTag("Human"))
            {
                human[i].transform.position = respawnPos[Random.Range(0, respawnPos.Length)].position;
            }
            else if (human[i].CompareTag("HiddenHuman"))
            {
                human[i].transform.position = spawnPos4HH[Random.Range(0, spawnPos4HH.Length)].position;
            }
            respawnTimer = 3.0f;
        }
    }

}
