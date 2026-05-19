using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Entities/PlayerStats")]
public class PlayerStats : EntityStats
{
    public float baseMaxStamina;
    public float baseHealPercentPerKill;
    public float baseStaminaPercentPerSecond;
    public float baseJumpStrength;
    public float baseStaminaCostPerAction = 1f;
    public float walkSpeedPercent;
    public float maxWalkSpeed;
    public AnimationClip[] groundAttacksClips;
    public AnimationClip[] airAttackClips;
}
