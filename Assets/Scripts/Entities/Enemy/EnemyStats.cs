using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Entities/EnemyStats")]
public class EnemyStats : EntityStats
{
    public float baseAttackCooldown;
    public float enemySafeRange;
}
