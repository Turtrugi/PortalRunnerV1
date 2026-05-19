using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Entity : MonoBehaviour
{
    //Approach: Fill all references in prefab's inspector

    #region Entity Stats
    //Approach: Initialize base stats on awake, Add bonus stats on Spawn method
    [SerializeField] protected EntityStats statsAsset;
    protected int attackDamage;
    protected int maxHealth;
    protected float moveSpeed;
    protected Vector2 attackKnockback;
    protected int health;
    protected virtual int Health
    {
        get { return health; }
        set {
            health = Mathf.Min(value, maxHealth);
        }
    }
    #endregion

    #region Component References
    [SerializeField] protected Rigidbody2D rb;
    [SerializeField] protected BoxCollider2D hurtBox;
    #endregion

    //Check Here for each animation parameter's behaviour
    #region Animator and parameter hashes
    //Approach: All entity states boolean(Moving, Attacking, Alive etc.) are stored as animator's parameters
    [SerializeField] protected Animator animator;
    protected int isMoving; //Only changed by script, Animator read only
    protected int attackTrigger; //Only fired by scripts, Animator read only
    protected int isHurt; //Changed and read by both script and animator, so the overwritting needs to be careful.
                          //isHurt should be written to true by script when entity gets damaged, and animator set it to false when hurt animation is finished
                          //The Animator sees it more as a trigger, the script needs it to determine CanMove
                          //Also, change the speed of the hurt animation to adjust stunlock duration
    protected int isAlive; //Only changed by script, Animator read only
    #endregion

    #region Movement related fields
    protected Vector2 moveDirection; //Vector2 since the game is in 2D
    protected bool CanMove => (!animator.GetBool(isHurt) && animator.GetBool(isAlive));
    #endregion


    protected virtual void Awake()
    {
        //Check here for entities required animator parameters
        #region Set animator parameter hashes
        isMoving = Animator.StringToHash("IsMoving");
        attackTrigger = Animator.StringToHash("Attack");
        isHurt = Animator.StringToHash("IsHurt");
        isAlive = Animator.StringToHash("IsAlive");
        #endregion

        #region Initialize stats
        attackDamage = statsAsset.baseAttackDamage;
        maxHealth = statsAsset.baseMaxHealth;
        moveSpeed = statsAsset.baseMoveSpeed;
        attackKnockback = statsAsset.baseAttackKnockBack;
        Health = maxHealth;
        #endregion
    }

    protected virtual void FixedUpdate()
    {
        Move();

        #region Check for death due to falling into void
        if (transform.position.y < GameManager.instance.deathYPos)
        {
            Die();
        }
        #endregion
    }

    protected virtual void Move()
    {
        //Approach: All movement checks are done in FixedUpdate()
        //rb.position is used to negate the hassle of dealing with wall hugging, as friction isn't present in this game
        if (CanMove && moveDirection != Vector2.zero)
        {
            rb.position += moveSpeed * Time.fixedDeltaTime * moveDirection;
            SetFacingDirection();
            animator.SetBool(isMoving, true);
        }
        else animator.SetBool(isMoving, false);
    }

    protected virtual void ChangeMoveDirection(Vector2 direction)
    {
        //Approach: All movement checks are done in FixedUpdate(), all entities should call this method to "request" movement
        moveDirection = direction;
    }

    protected virtual void SetFacingDirection()
    {
        //Approach: Transform X scaling is used for flipping characters(consistent for the entire game)
        //Directly set localscale without checking because this method is only called when a character moves successfully(moveDirection.x will not be 0)
        transform.localScale = new Vector2(moveDirection.normalized.x, transform.localScale.y);
    }

    protected virtual void Die()
    {
        animator.SetBool(isAlive, false);
    }

    public virtual void Spawn(Vector3 position)
    {
        //Changing rb.position will not update immediately as it is handled by physics frames
        //We need the transform position to update without delay because otehr scripts need to use it
        transform.position = position;
        Physics2D.SyncTransforms();
    }
    
    //overload for 3 stat bonus, e.g. enemies
    public virtual void Spawn(Vector3 position, int bonusAttackDamage, int bonusMaxHealth, float bonusMoveSpeed)
    {
        Spawn(position);
        attackDamage += bonusAttackDamage;
        maxHealth += bonusMaxHealth;
        moveSpeed += bonusMoveSpeed;
    }

    public virtual void Attack()
    {
        /*Approach: Attack Triggers are fired without knowing the current animation state(e.g. whether an entity is already attacking)
        This means we do not know whether each trigger actually successfully fired an attack, thus reducing stamina/putting attack on cooldown is dangerous
        This is a problem for entites with combo attacks, we have to fire the triggers to achieve combos
        But multiple triggers != multiple attack performed(multiple triggers can be launched during a attack that's performing)
        Hence we use a StateBehaviour script - AttackPerformedNotifier for signaling when an attack went off sucessfully

        Also we only check CanMove here, entity type specific checks are done on their own methods
        */

        if (CanMove) animator.SetTrigger(attackTrigger);
    }

    public abstract void AttackPerformed();
    //Here is where we reduce stamina/put attack on cooldown, read the comments of Attack() to know why
    //Entity type specific

    public virtual void AttackLanded(Entity target)
    {
        //Approach: Attacks should call this method when it lands, this will handle the values for dealing damage

        #region Set correct knockback
        //Knockback direction should be based on attacker's facing direction
        Vector2 knockback = attackKnockback * transform.localScale.x;
        #endregion

        target.DealDamage(attackDamage, knockback);
    }

    //Separate methods for damaging and healing as only Player heals
    public virtual void DealDamage(int amount, Vector2 knockback)
    {
        //This is for dealing damage to the component's owner, btw
        //This also checks for death
        if (!animator.GetBool(isAlive)) return;

        animator.SetBool(isHurt, true);
        Health -= amount;
        rb.AddForce(knockback);

        if (Health <= 0) Die();
    }

    public virtual void DealPercentDamage(float percent, Vector2 knockback)
    {
        int damage = (int)(maxHealth * percent / 100);
        DealDamage(damage, knockback);
    }

}
