using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHpController : MonoBehaviour
{
    [HideInInspector]public Slider slider;

    private void Awake()
    {
        slider = GetComponentInChildren<Slider>();
    }

    private void Start()
    {
        InitHP();
        PlayerController.Instance.ChangeHpAction += ChangeHP;                         //订阅修改最大血量
        PlayerController.Instance.ChangeCurrentHpAction += ChangeCurrentHp;           //订阅修改当前血量
    }


    private void OnDestroy()
    {
        PlayerController.Instance.ChangeHpAction -= ChangeHP;                             //取消订阅修改最大血量
        PlayerController.Instance.ChangeCurrentHpAction -= ChangeCurrentHp;               //取消订阅修改当前血量
    }


    private void InitHP()                                            //初始化HP
    {
        slider.maxValue = PlayerController.Instance.playerModel.hp;
        slider.value = PlayerController.Instance.playerModel.currentHp;
    }

    private void ChangeHP(int hp)                                //修改最大血量
    {
        slider.maxValue=hp;
    }
    private void ChangeCurrentHp(int currentHp)                  //修改当前血量
    {
        slider.value=currentHp;
    }


}
