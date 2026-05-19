using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

//Note: Use this for grounded enemies, the methods here are enough
public class Enemy : Entity
{
    #region Enemy exclusive stats
    protected EnemyStats enemyStatsAsset;
    protected float attackCooldown;
    protected float attackCooldownTimer;
    protected bool AttackReady => !isAttacking && (attackCooldownTimer < 0.01); //0.01 is used here instead of 0 because float shenanigans
    #endregion

    #region Enemy exclusive fields
    protected bool isAttacking = false; //For disabling movement when attacking, applicable to enemies only
    protected float enemySafeRange; //How far the enemy will run away until it stops
    private bool healedPlayer = false;
    #endregion

    //Fill The references in inspector
    #region Enemy exclusive references
    [SerializeField] protected Collider2D detectionZoneCol;
    #endregion

    protected override void Awake()
    {
        base.Awake();

        #region Initialize Enemy exclusive stats
        enemyStatsAsset = (EnemyStats)statsAsset;
        enemySafeRange = enemyStatsAsset.enemySafeRange;
        attackCooldown = enemyStatsAsset.baseAttackCooldown;
        attackCooldownTimer = 0f;
        #endregion
    }

    protected virtual void Start()
    {
        AddBonusStats();
    }

    protected virtual void Update()
    {
        #region Movement
        DecideMovement();
        #endregion

        #region Attack Cooldown
        if (!AttackReady)
        {
            attackCooldownTimer -= Time.deltaTime;
        }

        if (AttackReady && CanMove) detectionZoneCol.enabled = true; //Enable the detection zone once the attack cooldown ends
        #endregion
    }

    protected void AddBonusStats()
    {
        int stageNum = GameManager.instance.StageLevel - 1;
        attackDamage = (int)(attackDamage * Mathf.Pow(GameManager.instance.enemyStatMultiplierPerStage, stageNum));
        maxHealth = (int)(maxHealth * Mathf.Pow(GameManager.instance.enemyStatMultiplierPerStage, stageNum));
        Health = (int)(Health * Mathf.Pow(GameManager.instance.enemyStatMultiplierPerStage, stageNum));

        float stage1Distance = GameManager.instance.stage1IntendedDistance;
        float stageDistanceIncrease = GameManager.instance.percentDistanceIncreasePerStage;

        float addedAttackAtIntentedDistance = attackDamage * (GameManager.instance.enemyAttackMultiplierAtIntendedDistance - 1);
        float attackPerDistance = addedAttackAtIntentedDistance / stage1Distance / Mathf.Pow(stageDistanceIncrease + 1, stageNum);

        attackDamage += (int)(attackPerDistance * transform.position.x);

        float addedHealthAtIntentedDistance = attackDamage * (GameManager.instance.enemyHealthMultiplierAtIntendedDistance - 1);
        float healthPerDistance = addedAttackAtIntentedDistance / stage1Distance / Mathf.Pow(stageDistanceIncrease + 1, stageNum);

        maxHealth += (int)(healthPerDistance * transform.position.x);
        Health += (int)(healthPerDistance * transform.position.x);

    }

    protected void DecideMovement()
    {
        //Enemy run towards prefered distance from player if can attack, else run away
        //Also no jumping/flying upwards allowed

        if (isAttacking)
        {
            ChangeMoveDirection(new Vector2(0, 0));
            return;
        }

        Vector3 playerPos = Player.instance.transform.position;
        float xDistance = playerPos.x - transform.position.x;

        if (AttackReady) RunTowardsPlayer(xDistance);
        else RunAwayFromPlayer(xDistance);
    }

    protected void RunTowardsPlayer(float xDistance)
    {
        float xDirection = 0f;

        if (xDistance < 0.2 && xDistance > -0.2) //magic numbers here because it is not that important
        {
            xDirection = 0; //When the player is above the enemy, the enemy will stand in place
        }
        else if (xDistance > 0)
        {
            xDirection = 1;
        }
        else if (xDistance < 0)
        {
            xDirection = -1;
        }
        
        ChangeMoveDirection(new Vector2(xDirection, 0));
    }

    protected void RunAwayFromPlayer(float xDistance)
    {
        float xDirection = 0f;

        if (xDistance > 0)
        {
            if (xDistance < enemySafeRange) xDirection = -1;
            else xDirection = 0;
        }
        else if (xDistance < 0) 
        {
            if (-xDistance < enemySafeRange) xDirection = 1;
            else xDirection = 0;
        } 
        else if (xDistance == 0) xDirection = 1;

        ChangeMoveDirection(new Vector2(xDirection, 0));
    }

    public void TryAttack()
    {
        //Approach: An enemy's detection zone should call this method when a player collider is "detected"
        //This method will act like OnAttack() of Player class
        //The AttackPerformedNotifier should signal at state exit to facilitate accurate attack cooldown and prevent turning while attacking

        //Important: Enemies don't have combo attacks, so we know each trigger actually fires an attack

        if (AttackReady && CanMove)
        {
            isAttacking = true;
            detectionZoneCol.enabled = false;
            Attack();
        }
    }

    public override void AttackPerformed()
    {
        attackCooldownTimer = attackCooldown;
        isAttacking = false;
    }

    //Heal the player if the enemy is killed by an attack
    //Obviously, that means it should not be called under other circumstances
    //This can be refactored later if enemies will take damage from other sources
    //Also, do not use this method to suicide, use Die() instead
    public override void DealDamage(int amount, Vector2 knockback)
    {
        base.DealDamage(amount, knockback);
        detectionZoneCol.enabled = false;
        if (!healedPlayer && Health <= 0) 
        { 
            Player.instance.HealPlayer();
            healedPlayer = true;
        }
    }
}
