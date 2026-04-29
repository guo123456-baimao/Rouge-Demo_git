using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum BulletGrade
{
    Grade1,
    Grade2,
    Grade3
}


[CreateAssetMenu(fileName = "PlayerModel", menuName = "Date/Model/PlayerModel", order = 1)]
public class PlayerModel :ScriptableObject
{
    [Header("可升级")]
    public int level;                                                  //等级
    public int movSpeed=5;                                             //移动速度
    public int hp;                                                     //总血量
    public int currentHp;                                              //当前血量
    public BulletGrade currentBulletGrade=BulletGrade.Grade1;          //当前子弹等级
    public float bulletSpeed=10;                                       //子弹速度
    public int bulletCapacity=10;                                      //弹夹子弹容量            



    [Header("等级相关")]
    public int killNum = 0;                                           //层级击杀数
    public int levelExp;                                              //等级经验



    [Header("移动相关")]
    [HideInInspector]public bool isMoving;                                              //是否在移动
    [HideInInspector] public Vector2 movDir;                                            //移动方向
    
    [Header("位置相关")]
    [HideInInspector]public Vector2 PlayerPosition;                                     //玩家位置

    [Header("瞄准相关")]
    [HideInInspector]public Vector2 mousePosition;                                      //鼠标位置
    [HideInInspector]public Vector2 aimDir;                                             //瞄准方向，单位向量

    [Header("射击相关")]
    public int bulletDamage;                                        //子弹伤害
    [HideInInspector]public float shootTimer;                                           //射击计时器
    public float shootInterval;                                        //射击时间间隔
    [HideInInspector]public string currentBulletString;                                 //当前使用的子弹名
    [HideInInspector] public int currentBulletNum;                                      //当前弹夹子弹数量
    [HideInInspector] public bool isRuningIEnumerator;                                  //协程运行锁
    [HideInInspector] public bool isReloading;                                          //换弹锁
    [HideInInspector] public bool isPressingShoot;                                      //长按射击锁

    [Header("血量相关")]
    public bool isDead;                                                //是否死亡
    public bool deadLock;                                              //死亡锁,避免切换死亡方向

}
