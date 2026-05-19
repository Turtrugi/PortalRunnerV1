using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DetectionZoneScript : MonoBehaviour
{
    //Approach: Fill all references in prefab's inspector

    //Important: Enemy Attacks should disable the detection zone on anim start, there is no need to keep scanning when an attack already started
    //The enabling will be done in AttackPerformed(), since that is called when an attack ends

    #region References
    [SerializeField] private Enemy zoneOwner;
    #endregion

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //Physics Layers should be set to avoid hitting self/same entity types

        Entity entityComponent = collision.GetComponent<Entity>();

        if (entityComponent != null)
        {
            zoneOwner.TryAttack();
        }
    }
}
