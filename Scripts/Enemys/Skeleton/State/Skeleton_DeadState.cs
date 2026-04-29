using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Skeleton_DeadState : Skeleton_State
{
    public Skeleton_DeadState(Skeleton_StateMachine stateMachine, Skeleton_Controller skeleton, string animBoolName) : base(stateMachine, skeleton, animBoolName)
    {
    }

    public override void EnterState()
    {
        base.EnterState();
        PlayerController.Instance.playerModel.killNum++;
        PlayerController.Instance.playerModel.levelExp++;
        if (PlayerController.Instance.playerModel.levelExp >= 1)
        {
            PlayerController.Instance.playerModel.level++;                   //Éý¼¶
            PlayerController.Instance.UpdateChangeHptext();
            PlayerController.Instance.playerModel.currentBulletNum = 0;
            PlayerController.Instance.UpGradeBullet();
            PlayerController.Instance.playerModel.levelExp = 0;
            GameManager.Instance.SwitchUI(GameManager.Instance.propUiStr);                                                                 //ÔÝÍ£ÓÎÏ·
            AudioManager.instance.PlayAudioClip(AudioManager.instance.ui_click);
            PropManager.instance.SetUpProp();
        }
        skeleton.agent.isStopped = true;
        skeleton.StartCoroutine(WaitForTime());
    }

    public override void ExitState()
    {
        base.ExitState();
    }

    public override void UpdateState()
    {
        base.UpdateState();
    }

    IEnumerator WaitForTime()
    {
        yield return new WaitForSeconds(4f);
        PoolManager.Instance.RecycleObjToPool("Skeleton",skeleton.gameObject);
    }

}
