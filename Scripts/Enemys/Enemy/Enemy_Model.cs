using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Enemy_baseModle", menuName = "Date/Model/Enemy_baseModle", order = 2)]
public class Enemy_Model:ScriptableObject
{
    public float checkDistance;                                               //×·»÷¾àÀë
    public float attackDistance;                                              //¹¥»÷¾àÀë
    public float moveSpeed;                                                   //ÒÆ¶¯ËÙ¶È
    public int hp;                                                            //×î´óÑªÁ¿
    public int damaged;                                                       //ÉËº¦

    

}
