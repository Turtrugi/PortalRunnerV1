using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    //Approach: Fill all references in prefab's inspector

    #region References
    [SerializeField] private Entity attackOwner;
    #endregion

    #region Settings
    public float attackRadius;
    public LayerMask hitLayer;
    #endregion

    private void OnEnable()
    {
        Attack();
    }

    //Use raycast to avoid collider tunneling at high attack speed
    public void Attack()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, attackRadius, hitLayer);

        foreach (Collider2D collider2D in hits)
        {
            if (collider2D.TryGetComponent<Entity>(out var entityComponent))
            {
                attackOwner.AttackLanded(entityComponent);
            }

            if (collider2D.TryGetComponent<Projectiles>(out var projectile))
            {
                projectile.ReflectProjectile();
            }

            if (collider2D.TryGetComponent<PoisonGasScript>(out var poisonGas))
            {
                poisonGas.HitByPlayerAttack();
            }
        }
    }
}
