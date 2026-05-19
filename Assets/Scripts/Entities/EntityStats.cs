using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Entities/EntityStats")]
public class EntityStats : ScriptableObject
{
    public int baseAttackDamage;
    public int baseMaxHealth;
    public float baseMoveSpeed;
    public Vector2 baseAttackKnockBack;
}
