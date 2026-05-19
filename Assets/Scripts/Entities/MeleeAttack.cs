using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeleeAttack : MonoBehaviour
{
    //Approach: Fill all references in prefab's inspector

    #region References
    [SerializeField] private Entity attackOwner;
    #endregion

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //Physics Layers should be set to avoid hitting self/same entity types
        //No duplicate hits checking is done as hitboxes should only be present for 1 frame
        //Side Note: Melee Attacks should be set as Hitbox as the physics layer, Ranged projectiles should be set as Projectiles
        //This is because projectiles should be allowed to hit a tile and get blocked
        
        if (collision.TryGetComponent<Entity>(out var entityComponent))
        {
            attackOwner.AttackLanded(entityComponent);
            return;
        }
    }
}
