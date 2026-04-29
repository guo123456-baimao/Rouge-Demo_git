using UnityEngine;

[CreateAssetMenu(fileName = "PropDate", menuName = "Date/PropDate")]
public class PropDate : ScriptableObject                           //道具数据SO
{
    [Header("可添加")]
    public int movSpeed;                                              //玩家移动速度
    public float bulletSpeed;                                         //子弹速度
    public int bulletCapacity;                                        //弹夹子弹容量            
    public int hp;                                                    //总血量
    public int currentHp;                                            //当前血量
}
