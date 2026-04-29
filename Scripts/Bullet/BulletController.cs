using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletController : MonoBehaviour
{
    public BulletDate bulletDate;
    public string bulletPoolKey;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            int damage = PlayerController.Instance.playerModel.bulletDamage;
            Enemy_Controller enemy=collision.GetComponent<Enemy_Controller>();
            GameManager.Instance.TriggerImpulseSource(0.03f);
            enemy.DecreseHP(damage,enemy.enemyModle,enemy.stateMachine,enemy.deadState);
            if (enemy.isDead == true)
                return;
            PoolManager.Instance.RecycleObjToPool(bulletPoolKey, gameObject);
        }
        else if (collision.CompareTag("Wall"))
        {
            PoolManager.Instance.RecycleObjToPool(PlayerController.Instance.playerModel.currentBulletString, gameObject);
        }
    }
}
