using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PlayerHpText : MonoBehaviour
{
    public TextMeshProUGUI hpText;

    private void Awake()
    {
        hpText = GetComponentInChildren<TextMeshProUGUI>();
    }

    private void Start()
    {
        InitHpText();
    }

    private void InitHpText()
    {
        hpText.text="Lv : "+PlayerController.Instance.playerModel.level+"     "+
            "MaxHp : "+PlayerController.Instance.playerModel.hp+"      "+
            "CurrentHp : "+PlayerController.Instance.playerModel.currentHp;
    }

    public void ChangeText()                                 //slide的value改变时调用
    {
        hpText.text = "Lv : " + PlayerController.Instance.playerModel.level + "     " +
            "MaxHp : " + PlayerController.Instance.playerModel.hp + "      " +
            "CurrentHp : " + PlayerController.Instance.playerModel.currentHp;
    }
}
