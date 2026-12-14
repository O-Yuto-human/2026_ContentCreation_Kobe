using UnityEngine;
using System.Collections;
public class SpawnSystem : MonoBehaviour
{
    int[] spawnNum;
    int peopleNum = 6;
    int normalHumanNum = 4;
    float respawnTimer;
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
                while (isUsed4H[spawnNum[i]] == true); // false‚Ì‚Æ‚±‚ë‚É’l‚ª“ü‚ê‚ê‚é‚Ü‚ÅŒJ‚è•Ô‚·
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
            humanAI.Initialize(destinations, exitPoints, seManager, playerController, this);
        }
    }

    public float RespawnTimer()
    {
        respawnTimer -= Time.deltaTime;
        return respawnTimer;
    }

    public void Respawn()
    {
        for (int i = 0; i < peopleNum; i++)
        {
            if (CompareTag("Human"))
            {
                transform.position = respawnPos[Random.Range(0, respawnPos.Length)].position;
            }
            else if (CompareTag("HiddenHuman"))
            {
                transform.position = spawnPos4HH[Random.Range(0, spawnPos4HH.Length)].position;
            }
            respawnTimer = 3.0f;
        }
    }

    public void Respawn(HumanAI human)
    {
        StartCoroutine(RespawnCoroutine(human));
    }

    private IEnumerator RespawnCoroutine(HumanAI human)
    {
        human.gameObject.SetActive(false);

        yield return new WaitForSeconds(3.0f);

        human.gameObject.SetActive(true);
    }

}
