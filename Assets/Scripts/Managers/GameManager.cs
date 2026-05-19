using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    #region Game Settings
    public Vector3 playerSpawnPos;
    public int rightXBorder; //How far the map generates ahead of the player
    public int leftXBorder; //The maximum left distance from the player that the map can stay alive
                              //e.g. the ground/portals/islands should be destroyed when too far away from the player
    public float gameStartDelay; //Amount of time before the tiles start falling after a new level loads
    public float TileFallDelay; //How often a game chooses the leftmost tile to fall
    public float deathYPos; //Define the void height, entites that fall into void will die
    public float playerIntendedStatIncreasePerStage;
    public float stage1IntendedDistance;
    public float percentDistanceIncreasePerStage;
    public float enemyStatMultiplierPerStage;
    public float enemyAttackMultiplierAtIntendedDistance;
    public float enemyHealthMultiplierAtIntendedDistance;
    #endregion

    #region Fields
    public int StageLevel { 
        get 
        { 
            return stageLevel;
        } 
        set
        {
            stageLevel = value;
            UIManager.instance.UpdateStageText(StageLevel);
        } 
    }
    public int stageLevel;
    #endregion

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        if (SceneCommunicator.instance.isNewGame) //Fresh game
        {
            StageLevel = 1;

            Player.instance.Spawn(playerSpawnPos);
            StartNewLevel();
            UIManager.instance.StartGame();
        }
        else if (PlayerPrefs.HasKey("Stage")) //Has save data
        {
            LoadData();
        }
        
    }

    private void OnApplicationQuit()
    {
        SaveData();
    }

    private void SaveData()
    {
        PlayerPrefs.SetInt("Stage", StageLevel);
        PlayerPrefs.SetFloat("PlayerXPos", Player.instance.transform.position.x);
        PlayerPrefs.SetFloat("PlayerHealthPercent", Player.instance.GetPlayerHealthPercent());

        float[] statsArray = Player.instance.GetPlayerBonusStats();
        PlayerPrefs.SetInt("BonusAttack", (int)statsArray[0]);
        PlayerPrefs.SetInt("BonusHealth", (int)statsArray[1]);
        PlayerPrefs.SetFloat("BonusSpeed", statsArray[2]);
        PlayerPrefs.SetFloat("BonusStamina", statsArray[3]);

        PlayerPrefs.Save();
    }

    private void LoadData()
    {
        StageLevel = PlayerPrefs.GetInt("Stage", StageLevel);
        Vector3 spawnPos = new Vector3(PlayerPrefs.GetFloat("PlayerXPos"), playerSpawnPos.y, 0);
        Player.instance.SetPlayerHealthPercent(PlayerPrefs.GetFloat("PlayerHealthPercent"));

        float[] bonusStatArray = new float[4];
        bonusStatArray[0] = PlayerPrefs.GetInt("BonusAttack");
        bonusStatArray[1] = PlayerPrefs.GetInt("BonusHealth");
        bonusStatArray[2] = PlayerPrefs.GetFloat("BonusSpeed");
        bonusStatArray[3] = PlayerPrefs.GetFloat("BonusStamina");

        Player.instance.Spawn(spawnPos, bonusStatArray);
        StartNewLevel();
        UIManager.instance.PortalEffect(bonusStatArray, true);
    }

    private void LoadMenu()
    {
        SceneManager.LoadScene(0);
    }

    //Called when the game initializes
    private void StartNewLevel()
    {
        GroundManager.instance.StartNewLevel();
        IslandSpawner.instance.StartNewLevel();
        PortalGasSpawner.instance.StartNewLevel();
        EnemySpawner.instance.StartNewLevel();
    }

    public void PortalEntered(float[] bonusStats)
    {
        Player.instance.Spawn(playerSpawnPos, bonusStats);
        UIManager.instance.PortalEffect(bonusStats, false);
        StartNewLevel();
        StageLevel++;
    }

    public void EndGame()
    {
        UIManager.instance.EndGame();
        Invoke(nameof(LoadMenu), 3);
        PlayerPrefs.DeleteAll();
    }

}
