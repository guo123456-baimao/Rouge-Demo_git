using UnityEngine;

public class Skeleton_MoveState : Skeleton_State
{
    public Skeleton_MoveState(Skeleton_StateMachine stateMachine, Skeleton_Controller skeleton, string animBoolName) : base(stateMachine, skeleton, animBoolName)
    {
    }

    public override void EnterState()
    {
        base.EnterState();

        skeleton.moveDuringTime = skeleton.moveTime;

        if (skeleton.playerInCheckRange && PlayerController.Instance != null)                  // 若检测到玩家则直接追击；否则选一个 NavMesh 上的随机巡逻点
        {
            skeleton.agent.SetDestination(PlayerController.Instance.transform.position);
            skeleton.FlipToPlayer(skeleton.transform, PlayerController.Instance.transform, skeleton.enemyModle);
        }
        else
        {
            Vector3 center = new Vector3(skeleton.checkPointPosition.x, skeleton.checkPointPosition.y, 0f);
            Vector3 patrolPoint = skeleton.GetRandomPointOnNavMesh(center, skeleton.enemyModle.checkDistance);
            skeleton.agent.SetDestination(patrolPoint);
            Vector3 dir = (patrolPoint - skeleton.transform.position).normalized;                             // 根据目标方向立即翻转
            skeleton.FlipByMoveDirection(skeleton.transform, dir);
        }
    }

    public override void ExitState()
    {
        base.ExitState();
    }

    public override void UpdateState()
    {
        base.UpdateState();


        if (skeleton.playerInCheckRange && PlayerController.Instance != null)                                  //追击模式， 如果发现玩家则持续追击并朝向玩家
        {
            skeleton.agent.SetDestination(PlayerController.Instance.transform.position);
            skeleton.FlipToPlayer(skeleton.transform, PlayerController.Instance.transform, skeleton.enemyModle);
            return;
        }

        // 非追击模式，根据 agent 的当前移动向量翻转
        if (skeleton.agent != null)
        {
            Vector3 vel = skeleton.agent.velocity;
            skeleton.FlipByMoveDirection(skeleton.transform, vel);
        }

        // 非追击模式，到达巡逻点则转为 Idle
        if (skeleton.agent != null && !skeleton.agent.pathPending)
        {
            if (skeleton.agent.remainingDistance <= skeleton.agent.stoppingDistance)
            {
                stateMachine.ChangeState(skeleton.idleState);
                return;
            }
        }

        //超时后重新选点继续巡逻
        skeleton.moveDuringTime -= Time.deltaTime;
        if (skeleton.moveDuringTime <= 0f)
        {
            Vector3 center = new Vector3(skeleton.checkPointPosition.x, skeleton.checkPointPosition.y, 0f);
            Vector3 patrolPoint = skeleton.GetRandomPointOnNavMesh(center, skeleton.enemyModle.checkDistance);
            skeleton.agent.SetDestination(patrolPoint);
            skeleton.moveDuringTime = skeleton.moveTime;

            Vector3 dir = (patrolPoint - skeleton.transform.position).normalized;                           // 立即基于新目标方向翻转
            skeleton.FlipByMoveDirection(skeleton.transform, dir);
        }
    }
}
