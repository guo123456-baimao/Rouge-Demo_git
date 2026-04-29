using UnityEngine;

public class Skeleton_IdleState : Skeleton_State
{
    public Skeleton_IdleState(Skeleton_StateMachine stateMachine, Skeleton_Controller skeleton, string animBoolName) : base(stateMachine, skeleton, animBoolName)
    {
    }

    public override void EnterState()
    {
        base.EnterState();
        skeleton.idleDuringTime = skeleton.idleTime;

        if (skeleton.agent != null && skeleton.agent.hasPath)               // 进入 idle 时确保停止寻路
            skeleton.agent.ResetPath();
    }

    public override void ExitState()
    {
        base.ExitState();
    }

    public override void UpdateState()
    {
        base.UpdateState();

        skeleton.idleDuringTime -= Time.deltaTime;

    
        if (skeleton.idleDuringTime <= 0f || skeleton.playerInCheckRange == true)                        // 如果计时结束，或者在 idle 期间发现玩家进入检测范围 -> 切换到 Move（巡逻或追击）
        {
            stateMachine.ChangeState(skeleton.moveState);
        }
    }
}
