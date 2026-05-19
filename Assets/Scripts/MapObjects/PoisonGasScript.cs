using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PoisonGasScript : MonoBehaviour
{
    #region Game Settings
    [SerializeField] private float percentHealthDamage;
    [SerializeField] private float damageCooldown;
    private float damageCooldownTimer;
    #endregion

    #region Fields
    private List<Entity> targets = new List<Entity>();
    [SerializeField] private AudioClip poisonClip;
    [SerializeField] private Collider2D col;
    public int playerHitBoxLayerNum;
    #endregion

    #region Animator and animation hashes
    [SerializeField] private Animator animator;
    private int fadeTrigger;
    #endregion

    private void Start()
    {
        damageCooldownTimer = 0;
        fadeTrigger = Animator.StringToHash("Fade");
    }

    //Approach: Take care of dealing damage in Update, handle target selection in Triggers
    //So targets will be damaged even if they stand still

    private void Update()
    {
        if (damageCooldownTimer > 0) damageCooldownTimer -= Time.deltaTime;

        if (damageCooldownTimer < 0.01)
        {
            foreach (Entity target in targets)
            {
                target.DealPercentDamage(percentHealthDamage, Vector2.zero);
                AudioManager.instance.PlayOneShotGlobal(poisonClip, 1);
            }
            
            //Each cycle should damage all targets, so the timer reset is seperated from above
            if (targets.Count > 0)
            {
                damageCooldownTimer = damageCooldown;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent<Player>(out var player))
        {
            targets.Add(player);
            return;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent<Player>(out var player))
        {
            targets.Remove(player);
        }
    }

    public void HitByPlayerAttack()
    {
        col.enabled = false;
        animator.SetTrigger(fadeTrigger);
    }
}
