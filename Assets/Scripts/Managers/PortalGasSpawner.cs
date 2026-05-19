using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PortalGasSpawner : MonoBehaviour
{
    //Almost the same as Island Spawner

    public static PortalGasSpawner instance;

    #region References
    [SerializeField] private GameObject poisonGasPrefab;
    [SerializeField] private GameObject portalPrefab;
    #endregion

    #region Game Settings
    public float SpawnYPos;
    public float chunkRightWidth; //This is the chunksize/2
    public float chancePerChunk; //Chance that a chunk spawns an island, if no adj island
    public float startGameSpawnXPosMultipler;
    #endregion

    #region Fields
    private List<GameObject> spawnedList = new List<GameObject>();
    private List<GameObject> deleteList = new List<GameObject>();
    private int lastTriedTile;
    #endregion

    private void Awake()
    {
        instance = this;
    }

    private void Update()
    {
        //Very similar to that of GroundManager, so no explanation
        #region Delete the portals and gas on the left
        int playerTileNum = (int)Player.instance.transform.position.x;
        int resultLeftmostTile = playerTileNum - GameManager.instance.leftXBorder;
        deleteList.Clear();

        foreach (GameObject island in spawnedList)
        {
            int tileNumber = (int)(island.transform.position.x - 0.5f);
            if (tileNumber >= resultLeftmostTile) break;
            deleteList.Add(island);
        }

        foreach (GameObject island in deleteList)
        {
            spawnedList.Remove(island);
            Destroy(island);
        }
        #endregion

        #region Spawn islands on the right
        int targetTile = playerTileNum + GameManager.instance.rightXBorder;
        for (int i = lastTriedTile + (int)chunkRightWidth + 1; i <= targetTile; i += (int)chunkRightWidth + 1)
        {
            TrySpawn(i);
        }
        #endregion
    }

    private void TrySpawn(int tileNum)
    {
        float chanceNum = Random.value;

        if (chanceNum < chancePerChunk)
        {
            SpawnIsland(tileNum);
        }

        lastTriedTile = tileNum;
    }

    private void SpawnIsland(int tileNum)
    {
        float yPos = SpawnYPos;

        //Poison Gas and Portal is mutually exclusive and has a 50/50 chance of spawning either
        int randomNum = Random.Range(0, 2);
        GameObject prefabToSpawn = randomNum == 0 ? poisonGasPrefab : portalPrefab;

        GameObject island = Instantiate(prefabToSpawn, new Vector3(tileNum + 0.5f, yPos, 0), Quaternion.identity, transform);
        spawnedList.Add(island);
        SortSpawnedList();
    }

    private void SortSpawnedList()
    {
        spawnedList.Sort((a, b) => a.transform.position.x.CompareTo(b.transform.position.x));
    }

    private void DestroyLeftMost()
    {
        //Check if the ground below is actually deteled, then delete the Gas/Portal
        //Need to check two elements at a time since both height(ground, air) can have a portal/gas

        if (spawnedList.Count < 1) return;

        GameObject spawnedObject = spawnedList[0];
        int tileNum = (int)(spawnedObject.transform.position.x - 0.5f);
        if (tileNum <= GroundManager.instance.latestFallTile)
        {
            spawnedList.Remove(spawnedObject);
            Destroy(spawnedObject);
        }
    }

    public void StartNewLevel()
    {
        CancelInvoke(nameof(DestroyLeftMost));

        #region Delete all existing Gas/Portals
        foreach (GameObject island in spawnedList)
        {
            Destroy(island);
        }
        spawnedList.Clear();
        #endregion

        //We don't want portals/Gas to spawn next to the player at the start of the level
        TrySpawn((int)(GameManager.instance.rightXBorder * startGameSpawnXPosMultipler));

        //Same idea as that of island spawner
        InvokeRepeating(nameof(DestroyLeftMost), GameManager.instance.gameStartDelay, GameManager.instance.TileFallDelay * (chunkRightWidth + 1));
    }
}
