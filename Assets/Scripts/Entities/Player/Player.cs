using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

public class Player : Entity
{
    public static Player instance; //Player is a singleton

    #region Player exclusive stats
    private PlayerStats playerStatsAsset;
    private float maxStamina;
    private float healPercentPerKill;
    private float staminaPercentPerSecond;
    private float jumpStrength;
    private float staminaCostPerAction;
    private float stamina;
    private float Stamina
    {
        get { return stamina; }
        set 
        { 
            stamina = Mathf.Min(value, maxStamina);
            if (UIManager.instance != null) UIManager.instance.PlayerStaminaChanged(Stamina, maxStamina);
            if (!isAttacking) { AutoAttack();}
        }
    }
    protected override int Health
    {
        get => base.Health;
        set 
        { 
            base.Health = value; 
            if (UIManager.instance != null) UIManager.instance.PlayerHealthChanged(Health, maxHealth); 
        }
    }
    private float maxWalkSpeed;
    private float walkSpeedPercent;
    #endregion

    #region Player exclusive animator parameters
    protected int isGrounded; //Changed and read by script, Animator read only
    protected int jumpTrigger; //Only changed by script, Animator read only
    protected int isWalking; //Only Changed by script, Animator read only
    protected int groundAttackSpeed; //Only Changed by script, Animator read only
    protected int airAttackSpeed; //Only Changed by script, Animator read only
    #endregion

    [Header("Ground Raycast parameters")]
    #region Ground Raycast parameters
    [SerializeField] private float castDistance = 0.1f;
    [SerializeField] private ContactFilter2D groundLayer;
    private RaycastHit2D[] groundHits = new RaycastHit2D[5];
    #endregion

    [Header("Portal Raycast parameters")]
    #region Portal Raycast parameters
    [SerializeField] private LayerMask portalLayer;
    [SerializeField] private float raycastDistance;
    private Collider2D castedPortal;
    #endregion

    #region Player Exclusive Fields
    private bool autoAttack;
    private bool autoJump;
    private float defaultGroundAttackSpeed;
    private float defaultAirAttackSpeed;
    private bool isAttacking = false;
    #endregion

    protected override void Awake()
    {
        base.Awake();
        instance = this;

        #region Set Player exclusive animator parameters
        isGrounded = Animator.StringToHash("IsGrounded");
        jumpTrigger = Animator.StringToHash("Jump");
        isWalking = Animator.StringToHash("IsWalking");
        groundAttackSpeed = Animator.StringToHash("GroundAttackSpeed");
        airAttackSpeed = Animator.StringToHash("AirAttackSpeed");
        #endregion

        #region Initialize Player exclusive Stats
        playerStatsAsset = (PlayerStats)statsAsset;
        maxStamina = playerStatsAsset.baseMaxStamina;
        healPercentPerKill = playerStatsAsset.baseHealPercentPerKill;
        staminaPercentPerSecond = playerStatsAsset.baseStaminaPercentPerSecond;
        jumpStrength = playerStatsAsset.baseJumpStrength;
        staminaCostPerAction = playerStatsAsset.baseStaminaCostPerAction;
        Stamina = maxStamina;
        maxWalkSpeed = playerStatsAsset.maxWalkSpeed;
        walkSpeedPercent = playerStatsAsset.walkSpeedPercent;
        InvokeRepeating(nameof(RegenStamina), 1, 1);
        #endregion

        #region Find Default Attack Speed
        float avgGroundAttackLength = 0;
        foreach (AnimationClip clip in playerStatsAsset.groundAttacksClips)
        {
            avgGroundAttackLength += clip.length;
        }
        avgGroundAttackLength /= playerStatsAsset.groundAttacksClips.Length;
        defaultGroundAttackSpeed = 1 / avgGroundAttackLength;

        float avgAirAttackLength = 0;
        foreach (AnimationClip clip in playerStatsAsset.airAttackClips)
        {
            avgAirAttackLength += clip.length;
        }
        avgAirAttackLength /= playerStatsAsset.airAttackClips.Length;
        defaultAirAttackSpeed = 1 / avgAirAttackLength;
        #endregion
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();

        #region Set isGrounded
        bool groundHit = hurtBox.Cast(Vector2.down, groundLayer, groundHits, castDistance) > 0;
        bool isOnGround = (groundHit && Mathf.Abs(rb.velocity.y) < 0.01f);
        animator.SetBool(isGrounded, isOnGround);
        if (isOnGround) AutoJump();
        #endregion
    }

    protected override void Move()
    {
        if (CanMove && moveDirection != Vector2.zero)
        {
            bool walk = animator.GetBool(isWalking);
            float finalMoveSpeed = walk ? Mathf.Min(maxWalkSpeed, moveSpeed * walkSpeedPercent / 100) : moveSpeed;
            rb.position += finalMoveSpeed * Time.fixedDeltaTime * moveDirection;
            SetFacingDirection();
            animator.SetBool(isMoving, true);
        }
        else animator.SetBool(isMoving, false);
    }

    private void RegenStamina()
    {
        Stamina += maxStamina * staminaPercentPerSecond/100;
    }

    private void AdjustAttackSpeed()
    {
        //Increase player's attack speed if their stamina regen is faster than they can use it

        //Goal is to set the attack speed so that it takes the same amount of time to
        //regen an empty stamina bar to full, and the to deplete the stamina from full to empty

        float staminaPerSecond = staminaPercentPerSecond / 100 * maxStamina;

        if (defaultGroundAttackSpeed * animator.GetFloat(groundAttackSpeed) * staminaCostPerAction < staminaPerSecond)
        {
            float newAtkSpd = 2 * staminaPerSecond / staminaCostPerAction / defaultGroundAttackSpeed;
            animator.SetFloat(groundAttackSpeed, newAtkSpd);
        }

        if (defaultAirAttackSpeed * animator.GetFloat(airAttackSpeed) * staminaCostPerAction < staminaPerSecond)
        {
            float newAtkSpd = 2 * staminaPerSecond / staminaCostPerAction / defaultAirAttackSpeed;
            animator.SetFloat(airAttackSpeed, newAtkSpd);
        }
    }

    public void Spawn(Vector3 position, float[] bonusStats)
    {
        base.Spawn(position);

        //Add the stats
        attackDamage += (int)bonusStats[0];
        float healthPercent = Health / (float)maxHealth;
        maxHealth += (int)bonusStats[1];
        Health = (int)(maxHealth * healthPercent);
        moveSpeed += bonusStats[2];
        maxStamina += bonusStats[3];

        AdjustAttackSpeed();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Vector2 direction = context.ReadValue<Vector2>();
            ChangeMoveDirection(direction);
        }

        if (context.canceled)
        {
            ChangeMoveDirection(Vector2.zero);
        }
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            TryJump();
            autoJump = true;
        }
        if (context.canceled)
        {
            autoJump = false;
        }
    }

    public void TryJump()
    {
        //Approach: All Jump Checks are done here, as it is mutually inclusive to horizontal movement
        //No need to set IsGrounded manually as it is maintained in FixedUpdate
        if (CanMove && animator.GetBool(isGrounded) && Stamina > staminaCostPerAction)
        {
            Vector2 newVelocity = rb.velocity;
            newVelocity.y = 0f;
            rb.velocity = newVelocity;

            rb.AddForce(jumpStrength * Time.fixedDeltaTime * Vector2.up, ForceMode2D.Impulse);
            animator.SetTrigger(jumpTrigger);
            Stamina -= staminaCostPerAction;
        }
    }

    public void AutoJump()
    {
        if (autoJump)
        {
            TryJump();
        }
    }

    public void OnAttack(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            TryAttack();
            autoAttack = true;
        }
        if (context.canceled)
        {
            autoAttack = false;
        }
    }

    public void TryAttack()
    {
        if (Stamina > staminaCostPerAction) Attack();
    }

    public void AutoAttack()
    {
        if (autoAttack) TryAttack();

    }

    public void OnQuit(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Application.Quit();
        }
    }

    public void OnWalk(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            animator.SetBool(isWalking, true);
        }
        else if (context.canceled)
        {
            animator.SetBool(isWalking, false);
        }
    }

    public void OnEnterPortal(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Vector2 direction = new Vector2(transform.localScale.x, 0);
            RaycastHit2D raycastResult = Physics2D.Raycast(transform.position, direction, raycastDistance, portalLayer);
            castedPortal = raycastResult.collider;
            if (raycastResult.collider != null)
            {
                PortalScript portal = castedPortal.GetComponent<PortalScript>();
                if (portal != null) portal.EnterPortal();
            }
        }
    }

    protected override void Die()
    {
        base.Die();
        GameManager.instance.EndGame();
    }

    public override void AttackPerformed()
    {
        if (!isAttacking)
        {
            isAttacking = true;
            Stamina -= staminaCostPerAction;
        }
        else
        {
            isAttacking = false;
        }
    }

    public void HealPlayer()
    {
        //The player only heals upon killing enemies in this game
        Health += (int)(maxHealth * healPercentPerKill/100);
    }

    public float[] GetPlayerCurrentStats()
    {
        float[] statsArray = new float[4];
        statsArray[0] = attackDamage;
        statsArray[1] = maxHealth;
        statsArray[2] = moveSpeed;
        statsArray[3] = maxStamina;

        return statsArray;
    }

    public float[] GetPlayerBonusStats()
    {
        float[] statsArray = new float[4];
        statsArray[0] = attackDamage - playerStatsAsset.baseAttackDamage;
        statsArray[1] = maxHealth - playerStatsAsset.baseMaxHealth;
        statsArray[2] = moveSpeed - playerStatsAsset.baseMoveSpeed;
        statsArray[3] = maxStamina - playerStatsAsset.baseMaxStamina;

        return statsArray;
    }

    public float GetPlayerHealthPercent()
    {
        return Health / (float)maxHealth;
    }

    public void SetPlayerHealthPercent(float percent)
    {
        Health = (int)(maxHealth * percent);
    }
}
