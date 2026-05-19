using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    //Almost the same as Island Spawner

    public static EnemySpawner instance;

    #region References
    [SerializeField] private GameObject[] enemyPrefabs;
    #endregion

    #region Game Settings
    public float spawnYPos;
    public float flyingEnemySpawnYPos; //The flying enemy should handle adjusting itself after spawning
    public float chunkRightWidth; //This is the chunksize/2
    public float chancePerChunk; //Chance that a chunk spawns an island, if no adj island
    #endregion

    #region Fields
    private List<GameObject> spawnedEnemy = new List<GameObject>();
    private int lastTriedTile;
    #endregion

    private void Awake()
    {
        instance = this;
    }

    private void Update()
    {
        #region Spawn Enemies on the right
        int playerTileNum = (int)Player.instance.transform.position.x;
        int targetTile = playerTileNum + GameManager.instance.rightXBorder;
        for (int i = lastTriedTile + (int)chunkRightWidth + 1; i <= targetTile; i += (int)chunkRightWidth + 1)
        {
            TrySpawnEnemy(i);
        }
        #endregion
    }

    private void TrySpawnEnemy(int tileNum)
    {
        //Try both spawning on the ground and in the air

        float chanceNum = Random.value;

        if (chanceNum < chancePerChunk)
        {
            SpawnEnemy(tileNum);
        }

        lastTriedTile = tileNum;
    }

    private void SpawnEnemy(int tileNum)
    {
        int prefabID = Random.Range(0, enemyPrefabs.Length);

        GameObject enemy = Instantiate(enemyPrefabs[prefabID], new Vector3(tileNum + 0.5f, spawnYPos, 0), Quaternion.identity, transform);
        spawnedEnemy.Add(enemy);
    }

    public void StartNewLevel()
    {
        #region Delete all existing Enemies
        foreach (GameObject enemy in spawnedEnemy)
        {
            Destroy(enemy);
        }
        spawnedEnemy.Clear();
        #endregion

        //We don't want enemies to spawn next to the player at the start of the level
        TrySpawnEnemy(GameManager.instance.rightXBorder);
    }
}
