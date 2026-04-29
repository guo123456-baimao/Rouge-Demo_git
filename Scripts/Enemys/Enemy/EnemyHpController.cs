using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemyHpController : MonoBehaviour
{
    [HideInInspector]public Slider slider;
    [HideInInspector]public Enemy_Controller enemy;

    private void Awake()
    {
        slider = GetComponentInChildren<Slider>();
        enemy =GetComponent<Enemy_Controller>();
    }

    private void OnEnable()
    {

        InitHp();
        enemy.ChangeHpAction += ChangeHp;
        enemy.ChangeCueerentHpAction += ChangeCurrentHp;
    }

    private void OnDisable()
    {
        enemy.ChangeHpAction -= ChangeHp;
        enemy.ChangeCueerentHpAction -= ChangeCurrentHp;
    }

    private void InitHp()                                             //初始化HP
    {
        slider.maxValue = enemy.enemyModle.hp;
        slider.value=enemy.currentHp;
    }

    private void ChangeHp(int hp)                                    //修改最大血量
    {
        slider.maxValue = hp;
    }

    private void ChangeCurrentHp(int currentHp)                      //修改当前血量
    {
        slider.value = currentHp;
    }

}
