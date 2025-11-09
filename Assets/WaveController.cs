using UnityEngine;

public class WaveController : MonoBehaviour
{
    public GameObject enemyUfoPrefab;
    public GameObject greenBossPrefab;
    public Transform spawnPosition;
    float timeToSpawn;
    [SerializeField] static public float cooldown = 5f;
    [SerializeField] static public int amountToKillForBoss = 8;
    [SerializeField] private bool _isSpawning;
    public static int enemyKilledCounter;
    void Start()
    {
        enemyKilledCounter = 0;
    }
    void Update()
    {
        if (_isSpawning)
        {
            if ((Time.time > 10f) && (timeToSpawn > cooldown))
            {
                if (enemyKilledCounter >= amountToKillForBoss)
                {
                    Instantiate(greenBossPrefab, spawnPosition);
                    enemyKilledCounter = 0;
                }
                else Instantiate(enemyUfoPrefab, spawnPosition);
                timeToSpawn = 0f;
            }
            timeToSpawn += Time.deltaTime;
        }
    }
}
