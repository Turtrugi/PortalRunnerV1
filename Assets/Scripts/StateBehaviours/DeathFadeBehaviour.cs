using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeathFadeBehaviour : StateMachineBehaviour
{
    //Put this script onto the death anim of enemies
    public float fadeDuration;
    private float fadeTimer;
    private SpriteRenderer targetSprite;
    private float initialAlpha;
    public bool destroySelf = true;

    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        fadeTimer = 0;
        targetSprite = animator.GetComponent<SpriteRenderer>();
        initialAlpha = targetSprite.color.a;
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        fadeTimer += Time.deltaTime;

        float newAplhaPercent = 1 - (fadeTimer / fadeDuration); //Lerping the sprite alpha from 1 to 0

        if (fadeTimer < fadeDuration)
        {
            targetSprite.color = new Color(targetSprite.color.r, targetSprite.color.g, targetSprite.color.b, initialAlpha * newAplhaPercent);
        }
        else if (destroySelf) Destroy(animator.gameObject);
        else animator.gameObject.SetActive(false);
    }

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    //override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    
    //}

    // OnStateMove is called right after Animator.OnAnimatorMove()
    //override public void OnStateMove(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    // Implement code that processes and affects root motion
    //}

    // OnStateIK is called right after Animator.OnAnimatorIK()
    //override public void OnStateIK(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    // Implement code that sets up animation IK (inverse kinematics)
    //}
}
