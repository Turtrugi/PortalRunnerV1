using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class PortalScript : MonoBehaviour
{
    #region Game Settings
    [SerializeField] private float chanceRainbow;
    [SerializeField] private Color[] statColors = new Color[4];
    #endregion

    #region References
    [SerializeField] PlayerStats playerStats;
    [SerializeField] SpriteRenderer sprite;
    [SerializeField] AudioClip enterPortalClip;
    #endregion

    #region Animator Fields
    [SerializeField] Animator animator;
    private int rainbowTrigger;
    #endregion

    private float[] bonusStats = { 0, 0, 0, 0 };

    private void Start()
    {
        rainbowTrigger = Animator.StringToHash("Rainbow");
        RandomizeStats();
    }

    private void RandomizeStats()
    {
        int primaryStat = Random.Range(0, 4);

        float chance = Random.value;

        if (chance > chanceRainbow)
        {
            bonusStats[primaryStat] = CalcStatPerDistance(primaryStat) * transform.position.x;
            ChangeColor(primaryStat);
        }
        else
        {
            int secondaryStat = -1;
            do
            {
                secondaryStat = Random.Range(0, 4);
            }
            while (secondaryStat == primaryStat);
            
            bonusStats[primaryStat] = CalcStatPerDistance(primaryStat) * transform.position.x;
            bonusStats[secondaryStat] = CalcStatPerDistance(secondaryStat) * transform.position.x;

            animator.SetTrigger(rainbowTrigger);
        }

    }

    private void ChangeColor(int statID)
    {
        //No clue what this is but it works
        MaterialPropertyBlock _propBlock;
        _propBlock = new MaterialPropertyBlock();
        sprite.GetPropertyBlock(_propBlock);
        _propBlock.SetColor("_Color", statColors[statID]);
        sprite.SetPropertyBlock(_propBlock);
    }

    private float CalcStatPerDistance(int statID)
    {
        //Default formula:
        //playerbasestat * 1.44^stagelevel-1* 0.44 = statperdistanceUnit * 300 * 1.2^stagelevel-1
        float statIncreasePerStage = GameManager.instance.playerIntendedStatIncreasePerStage;
        float stageNum = GameManager.instance.StageLevel - 1;
        float stage1Distance = GameManager.instance.stage1IntendedDistance;
        float stageDistanceIncrease = GameManager.instance.percentDistanceIncreasePerStage;

        float intendedStat = Mathf.Pow(statIncreasePerStage + 1, stageNum) * statIncreasePerStage;
        float statPerDistance = intendedStat / stage1Distance / Mathf.Pow(stageDistanceIncrease + 1, stageNum);


        switch (statID)
        {
            case (0):
                return (playerStats.baseAttackDamage * statPerDistance);

            case (1):
                return (playerStats.baseMaxHealth * statPerDistance);

            case (2):
                return (playerStats.baseMoveSpeed * statPerDistance);

            case (3):
                return (playerStats.baseMaxStamina * statPerDistance);

            default:
                return 0;
        }
    }

    public void EnterPortal()
    {
        GameManager.instance.PortalEntered(bonusStats);
        AudioManager.instance.PlayOneShotGlobal(enterPortalClip, 1);
    }
}
