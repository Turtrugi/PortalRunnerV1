using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Projectiles : MonoBehaviour
{
    //Note: Rigidbody is used so the projectile can collide with the ground

    #region Projectile Values
    private FlyingEnemy attackOwner;
    private float speed;
    private Vector2 moveDirection;
    public float timeToLive;
    public bool reflected = false;
    #endregion

    //Fill references in inspector
    #region References
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Collider2D col;
    #endregion


    #region Animator and parameter hashes
    [SerializeField] Animator animator;
    private int collideTrigger;
    #endregion

    private void Awake()
    {
        #region Set animator parameter hashes
        collideTrigger = Animator.StringToHash("Collide");
        #endregion

        Invoke(nameof(Destroy), timeToLive);
    }

    private void FixedUpdate()
    {
        #region Movement
        rb.position += speed * Time.deltaTime * moveDirection;
        #endregion
    }

    //Approach: set the projectile properties after instantiating
    public void Initialize(FlyingEnemy owner, float moveSpeed, Vector2 direction)
    {
        attackOwner = owner;
        speed = moveSpeed;
        moveDirection = direction;

        transform.localScale = owner.transform.localScale;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //Note: Fading and Destroying is done in animator, same as enemies
        //Projectile should interact with Ground in Physics Layers

        Entity target = collision.GetComponent<Entity>();
        if (target != null && target == attackOwner && !reflected) return;

        animator.SetTrigger(collideTrigger); //Destroy as well if hit ground
        col.enabled = false; //Disable the collider so it doesn't hit multiple times

        if (target != null && target == attackOwner && reflected)
        {
            attackOwner.HitByOwnProjectile();
        }
        else if (target != null && target is Player)
        {
            attackOwner.AttackLanded(target);
        }
    }

    private void Destroy()
    {
        Destroy(gameObject);
    }

    public void ReflectProjectile()
    {
        reflected = true;
        moveDirection = (attackOwner.transform.position - transform.position).normalized;
        speed *= 2;
    }
}
