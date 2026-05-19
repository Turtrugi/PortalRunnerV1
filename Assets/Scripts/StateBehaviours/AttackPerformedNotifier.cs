using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackPerformedNotifier : StateMachineBehaviour
{
    public bool notifyOnEnter, notifyOnExit;
    private Entity attackOwner = null;
    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (notifyOnEnter)
        {
            if (attackOwner == null) attackOwner = animator.GetComponent<Entity>();
            if (attackOwner != null) attackOwner.AttackPerformed();
        }
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    //override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    
    //}

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (notifyOnExit)
        {
            if (attackOwner == null) attackOwner = animator.GetComponent<Entity>();
            if (attackOwner != null) attackOwner.AttackPerformed();
        }
    }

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
