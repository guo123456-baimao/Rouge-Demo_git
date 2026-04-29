using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerView : MonoBehaviour
{
    private Animator anim;
    private void Awake()
    {
        anim = GetComponent<Animator>();
    }

    public void SetAnimBool(string name,bool value)
    {
        anim.SetBool(name, value);
    }

    public void SetMoveAnimBool(bool up, bool down, bool left, bool right)                          //设置移动动画的bool值
    {
        anim.SetBool("move_up", up);
        anim.SetBool("move_down", down);
        anim.SetBool("move_left", left);
        anim.SetBool("move_right", right);
    }

    public void SetIdleAnimBool(bool up, bool down, bool left, bool right)                         //设置面朝动画的bool值
    {
        anim.SetBool("idle_up", up);
        anim.SetBool("idle_down", down);
        anim.SetBool("idle_left", left);
        anim.SetBool("idle_right", right);
    }


    public void SetDeadAnim(bool up,bool down,bool left,bool right)                              //设置死亡动画的bool值
    {
        anim.SetBool("dead_up",up);
        anim.SetBool("dead_down", down);
        anim.SetBool("dead_left", left);
        anim.SetBool("dead_right", right);
    }

    public void SetAnimSpause()
    {
        anim.speed = 0;              
    }

    public void SetDeadBool(bool isDead)
    {
        anim.SetBool("Dead",isDead);
    }


}
