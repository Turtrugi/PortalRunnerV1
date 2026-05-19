using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlyingEnemy : Enemy
{
    #region FlyingEnemy exclusive stats
    protected FlyingEnemyStats flyingEnemyStatsAsset;
    protected float projectileSpeed;
    #endregion

    #region FlyingEnemy exclusive fields
    Vector2 previousFacingDirection;
    #endregion

    #region FlyingEnemy exclusive References
    [SerializeField] Transform projectileFirePos; //make an empty child object as a pinpoint and fill this reference in inspector
    protected GameObject projectilePrefab; //Initialize at runtime
    #endregion

    protected override void Awake()
    {
        base.Awake();

        #region Initialize FlyingEnemy stats and References
        flyingEnemyStatsAsset = (FlyingEnemyStats)enemyStatsAsset;
        projectileSpeed = flyingEnemyStatsAsset.baseProjectileSpeed;
        projectilePrefab = flyingEnemyStatsAsset.projectilePrefab;
        #endregion
    }

    protected override void Start()
    {
        base.Start();
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        if (transform.position.x < GroundManager.instance.latestFallTile) rb.gravityScale = 1f;

        #region fly up
        if (transform.position.y < EnemySpawner.instance.flyingEnemySpawnYPos && rb.gravityScale < 0.1)
        {
            rb.position += moveSpeed * Time.fixedDeltaTime * Vector2.up;
        }
        #endregion
    }

    //Approach: For ranged enemies, use animation events to call this method
    protected void FireProjectile()
    {
        previousFacingDirection = transform.localScale;

        Vector3 playerPos = Player.instance.transform.position;
        Vector3 fireDirection = (playerPos - transform.position).normalized;

        Projectiles projectile = Instantiate(projectilePrefab, projectileFirePos.position, transform.rotation).GetComponent<Projectiles>();
        projectile.Initialize(this, projectileSpeed, (Vector2)fireDirection);
    }

    //This will need to be overridden completely because other entities apply knockback based on their current facing direction
    //Ranged enemies should apply it according to where they WERE facing
    //Hence we should record the facing direction where we fire the projectile
    public override void AttackLanded(Entity target)
    {
        Vector2 knockback = attackKnockback * previousFacingDirection.x;

        target.DealDamage(attackDamage, knockback);
    }

    public void HitByOwnProjectile()
    {
        DealDamage(0, Vector2.zero);
        rb.gravityScale = 1f;
    }
}
