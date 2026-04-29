using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Skeleton_HitState : Skeleton_State
{
    private float stateTime = 2f;
    private float duringTime;


    public Skeleton_HitState(Skeleton_StateMachine stateMachine, Skeleton_Controller skeleton, string animBoolName) : base(stateMachine, skeleton, animBoolName)
    {
    }

    public override void EnterState()
    {
        base.EnterState();
        duringTime = stateTime;
        skeleton.agent.isStopped = true;
    }

    public override void ExitState()
    {
        base.ExitState();
        skeleton.agent.isStopped = false;
        skeleton.isHitting = false;
    }

    public override void UpdateState()
    {
        base.UpdateState();
        duringTime -= Time.deltaTime;
        if (skeleton.isHitting==false)
        {
            if (skeleton.playerInCheckRange)
                stateMachine.ChangeState(skeleton.moveState);
            else
                stateMachine.ChangeState(skeleton.idleState);
            return;
        }

        if (duringTime<=0f&&skeleton.isHitting==true)
        {
            skeleton.isHitting =false;
            if (skeleton.playerInCheckRange)
                stateMachine.ChangeState(skeleton.moveState);
            else
                stateMachine.ChangeState(skeleton.idleState);
        }
    
    }
}
