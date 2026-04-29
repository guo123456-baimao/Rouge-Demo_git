using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class WeaponText : MonoBehaviour
{
    public TextMeshProUGUI bulletCountText;
    private void Awake()
    {
        bulletCountText =GetComponentInChildren<TextMeshProUGUI>();
    }

    private void Start()
    {
        InitCount();
    }

    private void InitCount()
    {
        bulletCountText.text = PlayerController.Instance.playerModel.bulletCapacity+"/"+PlayerController.Instance.playerModel.bulletCapacity;
    }

    public void ChangeBulletCount()
    {
        bulletCountText.text = PlayerController.Instance.playerModel.currentBulletNum + "/" + PlayerController.Instance.playerModel.bulletCapacity;
    }

    public void LoadingBullet()
    {
        bulletCountText.text ="loading...";
    }
}
