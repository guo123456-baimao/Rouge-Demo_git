using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwordController : MonoBehaviour
{
    public Transform tartget;
    public SwordSkill skill;
    public float speed = 90f;
    public float radius = 4f;

    public float initAngle;

    private void Awake()
    {
        if (tartget==null)
        {
            tartget = PlayerController.Instance.transform;
        }
    }

    private void Update()
    {
        if (skill.canUse)
        {
            if (tartget != null)
            {
                initAngle += speed * Time.deltaTime;

                float x = Mathf.Cos(initAngle * Mathf.Deg2Rad) * radius;
                float y = Mathf.Sin(initAngle * Mathf.Deg2Rad) * radius;
                transform.position = tartget.position+new Vector3(x,y,0);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (skill.canUse)
        {
            if (collision.CompareTag("Enemy"))
            {
                int damage = skill.damage;
                Enemy_Controller enemy = collision.GetComponent<Enemy_Controller>();
                AudioManager.instance.PlayAudioClip(AudioManager.instance.swordThrow);
                enemy.DecreseHP(damage, enemy.enemyModle, enemy.stateMachine, enemy.deadState);
            }
        }

    }


}
