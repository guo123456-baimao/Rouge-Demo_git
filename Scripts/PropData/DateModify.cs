using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DateModify : MonoBehaviour                         //附加给道具
{
    public bool useed = false;
    private PlayerModel playerModel;
    public Image image;
    public PropDate propDate;
    public string propName;

    private void Start()
    {
        PropManager.instance.dates.Add(this);
    }

    private void OnDestroy()
    {
        PropManager.instance.dates.Remove(this);
    }

    private void Update()
    {
        playerModel = PlayerController.Instance.playerModel;
        if (useed) 
        {
            AddModify();
        }
    }


    public void AddModify()
    {
        playerModel.movSpeed += propDate.movSpeed;
        playerModel.bulletSpeed += propDate.bulletSpeed;
        playerModel.bulletCapacity += propDate.bulletCapacity;
        playerModel.hp += propDate.hp;

        if (playerModel.currentHp+propDate.currentHp>=playerModel.hp)
        {
            playerModel.currentHp = playerModel.hp;
        }
        else
        {
            playerModel.currentHp += propDate.currentHp;
        }
        useed = false;
        PlayerController.Instance.UpdateChangeMaxHp(playerModel.hp);
        PlayerController.Instance.UpdateChangeCurrentHp(playerModel.currentHp);
        PlayerController.Instance.UpdateChangeBulletCount();
        PlayerController.Instance.UpdateChangeHptext();
    }

    public void RemoveModify()
    {
        playerModel.movSpeed -= propDate.movSpeed;
        playerModel.bulletSpeed -= propDate.bulletSpeed;
        playerModel.bulletCapacity -= propDate.bulletCapacity;
        playerModel.hp -= propDate.hp;
    }

}
