using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IslandSpawner : MonoBehaviour
{
    //Approach: Divide the map into chunks, spawning chance means the chance an island spawns in a chunk
    //Also a chunk is pinpointed with the leftmost tile

    public static IslandSpawner instance;

    #region References
    [SerializeField] private GameObject islandPrefab;
    #endregion

    #region Game Settings
    public float lowIslandYPos;
    public float highIslandYPos;
    public float chunkRightWidth; //This is the chunksize/2
    public float chancePerChunk; //Chance that a chunk spawns an island, if no adj island
    public float chainChance; //Chance that a chunk spawns an island, if adj island
    public float spawnHigherChance; //Chance an island will be higher in height, if adj island
    #endregion

    #region Fields
    private List<GameObject> islandList = new List<GameObject>();
    private List<GameObject> deleteList = new List<GameObject>();
    private int rightMostIslandTile;
    private int lastTriedTile;
    #endregion

    private void Awake()
    {
        instance = this;
    }

    private void Update()
    {
        //Very similar to that of GroundManager, so no explanation
        #region Delete the islands on the left
        int playerTileNum = (int)Player.instance.transform.position.x;
        int resultLeftmostTile = playerTileNum - GameManager.instance.leftXBorder;
        deleteList.Clear();

        foreach (GameObject island in islandList)
        {
            int tileNumber = (int)(island.transform.position.x - 0.5f);
            if (tileNumber >= resultLeftmostTile) break;
            deleteList.Add(island);
        }

        foreach(GameObject island in deleteList)
        {
            islandList.Remove(island);
            Destroy(island);
        }
        #endregion

        #region Spawn islands on the right
        int targetTile = playerTileNum + GameManager.instance.rightXBorder;
        for (int i = lastTriedTile + (int)chunkRightWidth + 1; i <= targetTile; i += (int)chunkRightWidth + 1)
        {
            TrySpawnIsland(i);
        }
        #endregion

    }

    private void TrySpawnIsland(int tileNum)
    {
        float chanceNum = Random.value;

        if ((tileNum > rightMostIslandTile + chunkRightWidth) && (tileNum <= rightMostIslandTile + (chunkRightWidth * 2 + 1))) //Has adj island
        {
            if (chanceNum < chainChance) //Spawn island
            {
                chanceNum = Random.value;
                if (chanceNum < spawnHigherChance) //Spawn High island
                {
                    SpawnIsland(tileNum, false);
                }
                else SpawnIsland(tileNum, true); //Spawn low island
            }
        }
        else if (chanceNum < chancePerChunk) //No adj island
        {
            SpawnIsland(tileNum, true);
        }

        lastTriedTile = tileNum;
    }

    private void SpawnIsland(int tileNum, bool lowIsland)
    {
        float yPos = lowIsland ? lowIslandYPos : highIslandYPos;
        GameObject island = Instantiate(islandPrefab, new Vector3(tileNum + 0.5f, yPos, 0), Quaternion.identity, transform);
        islandList.Add(island);
        SortSpawnedList();
        rightMostIslandTile = tileNum;
    }

    private void SortSpawnedList ()
    {
        islandList.Sort((a, b) => a.transform.position.x.CompareTo(b.transform.position.x));
    }

    private void DestroyLeftMostIsland()
    {
        //Check if the ground below is actually deteled, then delete the Island
        if (islandList.Count < 1) return;

        GameObject island = islandList[0];
        int tileNum = (int)(island.transform.position.x - 0.5f);
        if (tileNum <= GroundManager.instance.latestFallTile)
        {
            islandList.Remove(island);
            Destroy(island);
        }
    }

    public void StartNewLevel()
    {
        CancelInvoke(nameof(DestroyLeftMostIsland));

        #region Delete all existing islands
        foreach (GameObject island in islandList)
        {
            Destroy(island);
        }
        islandList.Clear();

        rightMostIslandTile = -GameManager.instance.leftXBorder;
        #endregion

        for (int i = -GameManager.instance.leftXBorder; i <= GameManager.instance.rightXBorder; i += (int)chunkRightWidth + 1)
        {
            TrySpawnIsland(i);
        }

        //Delete the islands periodically similar to ground tiles
        //the delete speed is adjusted to how big a chunk is, so the ground and islands delete at the same time
        InvokeRepeating(nameof(DestroyLeftMostIsland), GameManager.instance.gameStartDelay, GameManager.instance.TileFallDelay * (chunkRightWidth + 1));
    }
}
