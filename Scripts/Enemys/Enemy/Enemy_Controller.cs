using System;
using UnityEngine;
using UnityEngine.AI;

public class Enemy_Controller : MonoBehaviour
{
    public Enemy_Model enemyModle;                                 //数据层
    public Enemy_View enemyView;                                   //视图层


    public Enemy_StateMachine stateMachine;

    [Header("State信息")]
    public Enemy_State idleState;
    public Enemy_State moveState;
    public Enemy_State hitState;
    public Enemy_State deadState;
    public Enemy_State attackState;

    public float idleTime = 4f;                               //停留在idle的最大时间
    public float idleDuringTime;                            //idle计时器
    public float moveTime = 5f;                               //停留在move的最大时间
    public float moveDuringTime;                            //move计时器

    [Header("寻路信息")]
    public CheckTool checkToolPos;
    [HideInInspector] public NavMeshAgent agent;
    [Space]

    [Header("攻击信息")]
    public CheckTool attackToolPos;                     //攻击范围检测点,圆心

    [Header("即时信息")]
    public int currentHp;                                     //当前血量
    [HideInInspector] public int facDic = 1;                                    //右为1，左为-1
    [HideInInspector] public bool isRuningAttack = false;                       //正在攻击
    [HideInInspector] public bool isHitting = false;                            //被攻击
    [HideInInspector] public bool playerInCheckRange = false;                   //玩家进入检测点（唯一状态标志）
    [HideInInspector] public Vector2 attackPointPosition;                       //攻击点，非skeleton坐标
    [HideInInspector] public Vector2 checkPointPosition;                        //检测点，非skeleton坐标
    [HideInInspector] public bool isDead = false;                               //是否死亡

    public event Action<int> ChangeCueerentHpAction;                    //修改当前血量事件
    public event Action<int> ChangeHpAction;                            //修改最大血量事件

    public void InitCheckAndAttackPointRadiu(Enemy_Model model)                    //初始化怪物的检测点和攻击点的半径
    {
        checkToolPos.radius = model.checkDistance;
        attackToolPos.radius = model.attackDistance;
    }

    public void InintEnemyModle(Enemy_Model model, int hp)                         //初始化怪物信息（当前血量）
    {
        currentHp = hp;
        ChangeHpAction?.Invoke(hp);
        ChangeCueerentHpAction?.Invoke(hp);
    }

    public void UpdateCheckAndAttackPointPos(Enemy_Model model)                             //更新检测点和攻击点的位置，使其跟随怪物移动
    {
        checkPointPosition = checkToolPos.transform.position;
        attackPointPosition = attackToolPos.transform.position;
    }

 
    public void CheckPlayerForPersuit(Enemy_Model model, Enemy_State idleState, Enemy_State moveState, Enemy_StateMachine stateMachine)           // 检测玩家是否进入追击范围；在发现玩家时触发追击
    {
        if (isDead) return;

        if(isHitting) return;

        // 默认未发现
        playerInCheckRange = false;

        Collider2D[] colliders = Physics2D.OverlapCircleAll(checkPointPosition, model.checkDistance);
        foreach (Collider2D collider in colliders)
        {
            var player = collider.GetComponent<PlayerController>();
            if (player != null && player.playerModel.isDead == false)
            {
                playerInCheckRange = true;
                break;
            }
        }

        if (playerInCheckRange)
        {
            if (PlayerController.Instance != null)
                agent.SetDestination(PlayerController.Instance.transform.position);

            if (!isRuningAttack)
                stateMachine.ChangeState(moveState);
        }
       
    }

    public void CheckPlayerForAttack(Enemy_Model model, Enemy_StateMachine stateMachine, Enemy_State attackState)                             //检测可攻击玩家
    {
        if (isDead) return;

        if (isHitting) return;

        Collider2D[] colliders = Physics2D.OverlapCircleAll(attackPointPosition, model.attackDistance);
        foreach (Collider2D collider in colliders)
        {
            var player = collider.GetComponent<PlayerController>();
            if (player != null && player.playerModel.isDead == true)
            {
                stateMachine.ChangeState(moveState);
                break;
            }
            if (player != null && player.playerModel.isDead == false)
            {
                stateMachine.ChangeState(attackState);
                break;
            }
        }
    }

    public void FlipToPlayer(Transform enemyTransform, Transform playerTransform, Enemy_Model model)                                     //根据玩家方向翻转，追击时使用
    {
        float skeletonX = enemyTransform.position.x;
        float playerX = playerTransform.position.x;

        if (skeletonX > playerX && facDic == 1)
        {
            facDic = -1;
            enemyTransform.rotation = Quaternion.Euler(0, 180, 0);
        }
        else if (skeletonX < playerX && facDic == -1)
        {
            facDic = 1;
            enemyTransform.rotation = Quaternion.Euler(0, 0, 0);
        }
    }

    public void DecreseHP(int damage, Enemy_Model model, Enemy_StateMachine machine, Enemy_State deadStatte)                          //减少血量
    {
        if (isDead) return;
        isHitting = true;
        currentHp -= damage;
        ChangeCueerentHpAction?.Invoke(currentHp);

        ResManager.Instance.AssetLoadAsync<GameObject>("Damage-Text", (hd) =>
        {
            GameObject prefab = hd.Result;
            GameObject damageText = PoolManager.Instance.GetObjFormPool("damageText", prefab, transform.position, Quaternion.identity, PoolManager.Instance.damageTextPool);
            damageText.GetComponentInChildren<Damage_Text>().ChangeText(damage, Color.white);
        });

        CheckForDead(model, machine, deadStatte);
    }

    public void CheckForDead(Enemy_Model model, Enemy_StateMachine machine, Enemy_State deadStatte)                                //检测是否死亡
    {
        if (currentHp <= 0)
        {
            isDead = true;
            AudioManager.instance.PlayAudioClip(AudioManager.instance.enemy_die);
            machine.ChangeState(deadStatte);
        }
    }

    public void CheckBeHitting(Enemy_State hitState, Enemy_Model model, Enemy_StateMachine machine)                               //检测是否被攻击
    {
        if (isDead) return;
        if (isHitting)
        {
            machine.ChangeState(hitState);
        }
    }

    
    public Vector3 GetRandomPointOnNavMesh(Vector3 center, float radius, int findMaxCount = 30, float sampleDistance = 1.5f)                 // 在 NavMesh 上随机采样一个点
    {
        for (int i = 0; i < findMaxCount; i++)
        {
            Vector2 rand = UnityEngine.Random.insideUnitCircle * radius;
            Vector3 candidate = new Vector3(center.x + rand.x, center.y + rand.y, center.z);
            NavMeshHit hit;
            if (NavMesh.SamplePosition(candidate, out hit, sampleDistance, NavMesh.AllAreas))
            {
                return hit.position;
            }
        }
        return center;
    }

  
    public void FlipByMoveDirection(Transform enemyTransform, Vector3 moveDirection, float threshold = 0.1f)                         // 根据移动方向自动翻转（供巡逻时使用）
    {
        if (Mathf.Abs(moveDirection.x) < threshold) return;

        if (moveDirection.x > 0f && facDic == -1)
        {
            facDic = 1;
            enemyTransform.rotation = Quaternion.Euler(0, 0, 0);
        }
        else if (moveDirection.x < 0f && facDic == 1)
        {
            facDic = -1;
            enemyTransform.rotation = Quaternion.Euler(0, 180, 0);
        }
    }





}
