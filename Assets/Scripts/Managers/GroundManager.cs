using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundManager : MonoBehaviour
{
    //Note: Each tile should be 1 unit wide, so tile 0 should be at 0.5 xPos

    public static GroundManager instance;

    #region Object Pooling
    [SerializeField] private TileColumn tileColumnPrefab;
    public int objectPoolSize;
    private List<TileColumn> allTilesList = new List<TileColumn>();
    private List<TileColumn> spawnedTiles = new List<TileColumn>();
    private Queue<TileColumn> availableTiles = new Queue<TileColumn>();

    private List<TileColumn> tilesToRecycle = new List<TileColumn>();
    #endregion

    #region Game Settings
    public float tileSpawnYPos;
    #endregion

    #region Fields
    private int rightmostTile; //This is the tile number from the world view. e.g. tile 0 is at (0.5, ypos), tile 2 is at (2.5, ypos) etc.
    private bool maintainMap = false;
    public int latestFallTile; //This is to inform other spawners to destroy their objects too
    #endregion

    private void Awake()
    {
        instance = this;

        //Initialize the object pool

        for (int i = 0; i < objectPoolSize; i++)
        {
            TileColumn tileColumn = Instantiate(tileColumnPrefab, transform);
            tileColumn.gameObject.SetActive(false);
            allTilesList.Add(tileColumn);
            availableTiles.Enqueue(tileColumn);
        }
    }

    //Take care of spawning tiles on the right and destroying tiles on the left as the player runs to the right
    private void Update()
    {
        if (!maintainMap) return;

        #region Spawn tiles on the right-hand side
        //Approach: According to the tile player's currently standing on, find the furthest tile that should be spawned
        //Then spawn all the tiles from the present rightmost tile to the target(including the target)

        int playerTileNum = (int)Player.instance.transform.position.x;
        int targetTile = playerTileNum + GameManager.instance.rightXBorder;
        
        for (int i = rightmostTile + 1; i <= targetTile; i++)
        {
            SpawnTileColumn(i + 0.5f);
            rightmostTile = i;
        }

        #endregion

        #region Recycle tiles on the left
        //Approach: The SpawnedList should always be sorted in ascending order of xPos
        //So loop through the list and recycle all the tiles that are far away from the player, and stop when we find a tile that isn't far away

        int resultLeftmostTile = playerTileNum - GameManager.instance.leftXBorder;
        tilesToRecycle.Clear();
        foreach (TileColumn tileColumn in spawnedTiles)
        {
            int tileNumber = (int)(tileColumn.transform.position.x - 0.5f);
            if (tileNumber >= resultLeftmostTile) break;

            tilesToRecycle.Add(tileColumn);
        }

        foreach (TileColumn tileToRemove in tilesToRecycle)
        {
            tileToRemove.RecycleTile();
        }
        #endregion
    }

    private void SortSpawnedList()
    {
        spawnedTiles.Sort((a, b) => a.transform.position.x.CompareTo(b.transform.position.x));
    }

    private float CalcTileXPos(int tileNumberFromPlayer)
    {
        int playerTileNum = (int)Player.instance.transform.position.x; //The tile number that player is standing on, e.g. x = 1.5, tileNum = 1

        int targetTile = playerTileNum + tileNumberFromPlayer;

        return targetTile + 0.5f;
    }

    private void SpawnTileColumn(float xPos)
    {
        TileColumn tileColumn = availableTiles.Dequeue();
        tileColumn.transform.position = new Vector3(xPos, tileSpawnYPos, 0);
        tileColumn.gameObject.SetActive(true);
        spawnedTiles.Add(tileColumn);
        SortSpawnedList();
    }

    private void MakeTileFall()
    {
        //Loop: If the leftmost tile is already falling, then try to recycle the tile to the right

        int tileIndex = 0;
        while (tileIndex < spawnedTiles.Count)
        {
            TileColumn targetTile = spawnedTiles[tileIndex];
            if (targetTile.isFalling) tileIndex++;
            else
            {
                targetTile.RecycleTile();
                latestFallTile = (int)(targetTile.transform.position.x - 0.5f);
                break;
            }
        }
    }

    public void StartNewLevel()
    {
        //Clear the map and generate from leftmost tile up until the rightmost tile according to the rightXBorder

        CancelInvoke(nameof(MakeTileFall));
        maintainMap = false;

        tilesToRecycle.Clear();
        foreach (TileColumn tileColumn in spawnedTiles)
        {
            tilesToRecycle.Add(tileColumn);
        }
        foreach (TileColumn tileToRemove in tilesToRecycle)
        {
            RecycleTile(tileToRemove);
        }

        for (int i = -GameManager.instance.leftXBorder; i <= GameManager.instance.rightXBorder; i++)
        {
            SpawnTileColumn(CalcTileXPos(i));
        }

        rightmostTile = (int)Player.instance.transform.position.x + GameManager.instance.rightXBorder;

        maintainMap = true;
        InvokeRepeating(nameof(MakeTileFall), GameManager.instance.gameStartDelay, GameManager.instance.TileFallDelay);
    }

    public void RecycleTile(TileColumn tileColumn)
    {
        spawnedTiles.Remove(tileColumn);
        SortSpawnedList();
        availableTiles.Enqueue(tileColumn);

        tileColumn.gameObject.SetActive(false);
    }
}
