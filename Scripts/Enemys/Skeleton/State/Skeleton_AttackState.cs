using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Skeleton_AttackState : Skeleton_State
{
    public Skeleton_AttackState(Skeleton_StateMachine stateMachine, Skeleton_Controller skeleton, string animBoolName) : base(stateMachine, skeleton, animBoolName)
    {
    }

    public override void EnterState()
    {
        base.EnterState();
        skeleton.isRuningAttack = true;
        skeleton.agent.isStopped = true;
    }

    public override void ExitState()
    {
        base.ExitState();
        skeleton.agent.isStopped = false;
    }

    public override void UpdateState()
    {
        base.UpdateState();
    }

    
}
