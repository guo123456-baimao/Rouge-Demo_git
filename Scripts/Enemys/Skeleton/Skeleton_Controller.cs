using UnityEngine;
using UnityEngine.AI;

public class Skeleton_Controller : Enemy_Controller
{
    private void Awake()
    {

        agent = GetComponent<NavMeshAgent>();

        stateMachine = new Skeleton_StateMachine();


        idleState = new Skeleton_IdleState((Skeleton_StateMachine)stateMachine, this, "Idle");
        moveState = new Skeleton_MoveState((Skeleton_StateMachine)stateMachine, this, "Move");
        hitState = new Skeleton_HitState((Skeleton_StateMachine)stateMachine, this, "Hit");
        deadState = new Skeleton_DeadState((Skeleton_StateMachine)stateMachine, this, "Dead");
        attackState = new Skeleton_AttackState((Skeleton_StateMachine)stateMachine, this, "Attack");

    }


    private void OnEnable()
    {
        stateMachine.InitState(idleState);                                    //初始化怪物状态
        InitCheckAndAttackPointRadiu(enemyModle);                            //初始化检测点和攻击点的半径

        agent.updateRotation = false;
        agent.updateUpAxis = false;
        agent.speed = enemyModle.moveSpeed;

        InintEnemyModle(enemyModle, enemyModle.hp);                     //初始化怪物信息（当前血量）

    }



    private void Update()
    {

        moveDuringTime -= Time.deltaTime;



        transform.position = new Vector3(transform.position.x, transform.position.y, 0);            //由于NavMeshAgent会改变z轴位置，所以每帧将z轴位置重置为0

        stateMachine.currentState.UpdateState();


        UpdateCheckAndAttackPointPos(enemyModle);                                                //每帧更新检测点和攻击点的位置，使其跟随怪物移动
        CheckPlayerForPersuit(enemyModle, idleState, moveState, stateMachine);                      //检测玩家是否进入追击范围
        CheckPlayerForAttack(enemyModle, stateMachine, attackState);                               //检测玩家是否进入攻击范围
        CheckBeHitting(hitState, enemyModle, stateMachine);                                        //检测怪物是否被攻击
    }



    public void SetAttackFalse()                               //攻击动画结束时调用，将攻击状态重置为false
    {
        isRuningAttack = false;
    }

    public void AnimCheckAttack()                              //攻击动画检测是否攻击到玩家
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(attackPointPosition, enemyModle.attackDistance);
        foreach (var collider in colliders)
        {
            if (collider.GetComponent<PlayerController>())
            {
                AudioManager.instance.PlayAudioClip(AudioManager.instance.enemy_attack);
                collider.GetComponent<PlayerController>().DecreseHp(enemyModle.damaged);
            }
        }
    }

    public void SetIsHittingFalse()                                   //被攻击动画结束时调用，将被攻击状态重置为false
    {
        isHitting = false;
    }


}
