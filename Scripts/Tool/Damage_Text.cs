using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Damage_Text : MonoBehaviour
{
    [HideInInspector] public TextMeshProUGUI textMeshPro;
    private float moveSpeed = 10f;
    private float time = 2f;                          // 消失总时长
    private float duringTime;                        // 剩余时间
    private Color originColor = Color.white;         // 原始颜色（包含 rgb）
    private float originAlpha = 1f;                  // 原始 alpha

    private void Awake()
    {
        textMeshPro = GetComponentInChildren<TextMeshProUGUI>();
    }

    private void OnEnable()
    {
        duringTime = time;
        if (textMeshPro != null)
        {
            originColor = textMeshPro.color;
            originAlpha = originColor.a;
        }

    }


    private void Update()
    {
        transform.Translate(0,moveSpeed*Time.deltaTime,0);
        duringTime-= Time.deltaTime;

        float t = duringTime / time;                      // 从 1 -> 0
        Color c = originColor;
        c.a = originAlpha * t;
        textMeshPro.color = c;

        if (duringTime<=0)
        {
            PoolManager.Instance.RecycleObjToPool("damageText",gameObject);
        }
    }

    public void ChangeText(int damage,Color color)
    {
        textMeshPro.text = damage.ToString();
        textMeshPro.color = color;

        originColor=textMeshPro.color;
        originColor = color;
        originAlpha = color.a;
        
        duringTime = time;                                // 重置计时器，确保每次显示都从头渐隐
    }


}
