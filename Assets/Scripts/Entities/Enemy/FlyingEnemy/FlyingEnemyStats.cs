using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Entities/FlyingEnemyStats")]
public class FlyingEnemyStats : EnemyStats
{
    public float baseProjectileSpeed;
    public GameObject projectilePrefab;
}
