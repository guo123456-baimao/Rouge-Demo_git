using System.Collections;
using UnityEngine;

public class ThunderSkill : Skill
{
    private LineRenderer _line;

    private GameObject prefab;
    public float radius;
    public int damage;
    public float coolDownTime;
    private float duration;

    void Awake()
    {
        _line = GetComponent<LineRenderer>();
        _line.positionCount = 36;
        duration = 0;
        ResManager.Instance.AssetLoadAsync<GameObject>("Thunder", (hd) =>
        {
            prefab = hd.Result;
            PoolManager.Instance.PreWarmPool("Thunder", hd.Result, 5, PoolManager.Instance.thunderPool);
        });
    }




    private void OnDestroy()
    {
        PropManager.instance.skills.Remove(this);
    }


    private void Start()
    {
        PropManager.instance.skills.Add(this);
        transform.position = PlayerController.Instance.transform.position;

    }

    void Update()
    {
        if (canUse)
        {
            duration-= Time.deltaTime;
            transform.position = PlayerController.Instance.transform.position;
            DrawCircle();

            Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position,radius);
            foreach (var col in colliders)
            {
                if (col.CompareTag("Enemy")&&duration<=0&&col.GetComponent<Enemy_Controller>().isDead==false)
                {
                    duration = coolDownTime;
                    Enemy_Controller enemy = col.GetComponent<Enemy_Controller>();
                    GameObject obj = PoolManager.Instance.GetObjFormPool(
                        "Thunder",
                        prefab, 
                        new Vector3(enemy.transform.position.x, enemy.transform.position.y, 0.8f), 
                        Quaternion.
                        identity, PoolManager.Instance.thunderPool);
                    AudioManager.instance.PlayAudioClip(AudioManager.instance.thunder);
                    StartCoroutine(DecreseHp(enemy));
                    StartCoroutine(ReclycalThunder(obj));
                }
            }
        }
    }

    void DrawCircle()
    {
        for (int i = 0; i < _line.positionCount; i++)
        {
            float angle = 2 * Mathf.PI * i / _line.positionCount;
            float x = Mathf.Cos(angle) * radius;
            float y = Mathf.Sin(angle) * radius;
            _line.SetPosition(i, transform.position + new Vector3(x, y, 0));
        }
    }


    IEnumerator DecreseHp(Enemy_Controller enemy)
    {
        yield return new WaitForSeconds(0.4f);
        enemy.DecreseHP(damage, enemy.enemyModle, enemy.stateMachine, enemy.deadState);
    }

    IEnumerator ReclycalThunder(GameObject prefab)
    {
        yield return new WaitForSeconds(2f);
        PoolManager.Instance.RecycleObjToPool("Thunder",prefab);
    }
}
