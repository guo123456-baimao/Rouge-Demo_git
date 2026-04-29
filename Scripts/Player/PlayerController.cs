using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;

public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance;
    public PlayerModel playerModel;                                    //数据层
    public WeaponText weaponText;
    public PlayerHpText hpText;
    [HideInInspector] public  Rigidbody2D rb;
    [SerializeField] private PlayerView playerView;                    //表现层
    [HideInInspector] public PlayerInput playerInput;

    [Header("子弹预制体")]
    private GameObject currentBullePrefab;                              //当前子弹预制体

    public event Action<int> ChangeCurrentHpAction;                               //修改当前血量事件
    public event Action<int> ChangeHpAction;                                      //修改最大血量事件



    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        rb = GetComponent<Rigidbody2D>();
        playerInput = GetComponent<PlayerInput>();
    }

    private void Start()
    {
        playerInput.SwitchCurrentActionMap("Act");
        ResetShootState();

        InitBullet();                                                   // 初始化弹夹子弹数，加载对应等级子弹预制体，同时预热对象池
        InitPlayerModle(false,false);                                //初始化玩家信息
    }

    

    private void Update()
    {
        playerModel.isMoving = rb.velocity.magnitude > 0.1f;
        playerModel.PlayerPosition = transform.position;
        ReloadBullet();
        playerModel.shootTimer -= Time.deltaTime;
        playerModel.mousePosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        CalculateMouseFacDir();
    }

    private void OnEnable()
    {
        playerInput.onActionTriggered += PlayerInputActions;
    }

    private void OnDisable()
    {
        playerInput.onActionTriggered -= PlayerInputActions;
    }

    private void PlayerInputActions(InputAction.CallbackContext ctx)                   //输入事件分发
    {
        switch (ctx.action.name)
        {
            case "move":
                OnMove(ctx);
                break;
            case "Fire":
                ShootBullet(ctx);
                break;
        }
    }

    private void OnMove(InputAction.CallbackContext ctx)                            //移动
    {
        playerModel.movDir = ctx.ReadValue<Vector2>().normalized;
        rb.velocity = playerModel.movDir * playerModel.movSpeed;
    }

    private void CalculateMouseFacDir()                                     //计算朝向,瞄准方向以及播放动画
    {
        Vector2 dir = playerModel.mousePosition - (Vector2)transform.position;
        playerModel.aimDir = dir.normalized;
        float angle = Vector2.SignedAngle(Vector2.right, dir);

        bool right = Mathf.Abs(angle) <= 45f;
        bool left = Mathf.Abs(angle) >= 135f;
        bool up = angle > 45f && angle < 135f;
        bool down = angle < -45f && angle > -135f;

        if (playerModel.isDead==true&&playerModel.deadLock==false)
        {
            playerView.SetDeadBool(true);
            playerView.SetMoveAnimBool(false, false, false, false);
            playerView.SetIdleAnimBool(false, false, false, false);
            playerView.SetDeadAnim(up, down, left, right);
            playerModel.deadLock = true;
            playerInput.SwitchCurrentActionMap("UI");
            return;
        }
        else if(playerModel.isDead==false)
        {
            playerView.SetDeadBool(false);
            if (playerModel.isMoving&&playerModel.isDead==false)                               // 移动时播放移动动画
            {
                playerView.SetIdleAnimBool(false, false, false, false);
                playerView.SetMoveAnimBool(up, down, left, right);
            }
            else if(playerModel.isMoving==false&&playerModel.isDead==false)                     // 静止时播放面朝动画
            {
                playerView.SetMoveAnimBool(false, false, false, false);
                playerView.SetIdleAnimBool(up, down, left, right);
            }
            
        }


    }

    private void ShootBullet(InputAction.CallbackContext ctx)                       //发射子弹，区分点射和长按连射，并处理换弹逻辑
    {
        if (playerModel.isReloading) return;                                 // 换弹时禁止一切射击

        // 长按连射
        if (ctx.interaction is HoldInteraction)
        {
            playerModel.shootInterval = 0.2f;                                            // 长按射击间隔固定为0.2秒，
            if (ctx.phase == InputActionPhase.Started)
            {
                playerModel.isPressingShoot = true;
                if (!playerModel.isRuningIEnumerator && playerModel.currentBulletNum > 0)                 //没开启协程且有子弹才开协程
                {
                    StartCoroutine(ShootBulletsForHold());
                }
            }
            else if (ctx.phase == InputActionPhase.Canceled)
            {
                playerModel.isPressingShoot = false;
            }
        }
        // 点射
        else if (ctx.interaction is TapInteraction)
        {
            playerModel.shootInterval = 0.4f;                                            // 点射射击间隔固定为0.4秒，
            if (ctx.phase == InputActionPhase.Performed)
            {
                if (playerModel.currentBulletNum <= 0)                          // 子弹打空自动换弹
                {
                    StartCoroutine(WaitForReload());                
                    return;
                }
                if (playerModel.shootTimer < 0)                                            // 点射间隔到了才允许射击
                {
                    FireOneBullet();
                    playerModel.shootTimer = playerModel.shootInterval;
                }
            }
        }
    }

    private void FireOneBullet()                                                      //发射单发子弹
    {
        GameObject bullet = PoolManager.Instance.GetObjFormPool(playerModel.currentBulletString,
                                            currentBullePrefab,
                                            transform.position,
                                            Quaternion.identity,
                                            PoolManager.Instance.bulletPool);
        BulletController bc = bullet.GetComponent<BulletController>();
        bc.bulletPoolKey = PlayerController.Instance.playerModel.currentBulletString;

        playerModel.currentBulletNum--;
        weaponText.ChangeBulletCount();
        bullet.GetComponent<Rigidbody2D>().velocity = playerModel.aimDir * playerModel.bulletSpeed; // 设置子弹速度
    }

    IEnumerator ShootBulletsForHold()                                                //长按射击
    {
        playerModel.isRuningIEnumerator = true; // 加锁，防止协程重复开启

        while (playerModel.isPressingShoot && playerModel.currentBulletNum > 0)
        {
            FireOneBullet();
            yield return new WaitForSeconds(playerModel.shootInterval);
            // 子弹打空自动换弹
            if (playerModel.currentBulletNum <= 0)
            {
                StartCoroutine(WaitForReload());
            }
        }


        playerModel.isRuningIEnumerator = false; // 解锁
    }

    public void ReloadBullet()                          //主动换弹，按R键触发
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            StartCoroutine(WaitForReload());
        }
    }




    IEnumerator WaitForReload()                                            //换弹
    {
        if (playerModel.isReloading) yield break;
        playerModel.isReloading = true;

        Debug.Log("装弹中...");
        weaponText.LoadingBullet();
        yield return new WaitForSeconds(1.5f);
        playerModel.currentBulletNum = playerModel.bulletCapacity;
        Debug.Log("装弹完成");
        weaponText.ChangeBulletCount();

        playerModel.isReloading = false;
    }

    public void SwitchBulletGrade(BulletGrade bulletGrade)                         //切换子弹等级，加载对应的子弹预制体
    {
        string newKey;
        switch (bulletGrade)
        {
            case BulletGrade.Grade1:
                newKey = "Bullet_Grade1";
                break;
            case BulletGrade.Grade2:
                newKey = "Bullet_Grade2";
                break;
            case BulletGrade.Grade3:
                newKey = "Bullet_Grade3";
                break;
            default:
                newKey = "Bullet_Grade1";
                break;
        }

        ResManager.Instance.AssetLoadAsync<GameObject>(newKey, (handle) =>
        {
            var prefab = handle.Result;
            if (prefab == null)
            {
                Debug.LogError("[PlayerController] 加载子弹预制体失败: " + newKey);
                return;
            }

            PoolManager.Instance.ClearPool(newKey);

            currentBullePrefab = prefab;
            playerModel.currentBulletString = newKey;

            var bc = currentBullePrefab.GetComponent<BulletController>();
            if (bc != null)
                playerModel.bulletDamage = bc.bulletDate.damage;

            PoolManager.Instance.PreWarmPool(playerModel.currentBulletString,
                                         currentBullePrefab,
                                         playerModel.bulletCapacity,
                                         PoolManager.Instance.bulletPool);

            Debug.Log("[PlayerController] 子弹等级载入并预热完成: " + newKey);
        });
    }

    public void UpGradeBullet()
    {
        if (playerModel.currentBulletGrade== BulletGrade.Grade3)
        {
            return;
        }

        PoolManager.Instance.ClearPool(playerModel.currentBulletString);

        foreach (var bullet in FindObjectsOfType<BulletController>())
        {
            Destroy(bullet.gameObject);
        }

        if (playerModel.currentBulletGrade==BulletGrade.Grade1)
        {
            playerModel.currentBulletGrade = BulletGrade.Grade2;
            SwitchBulletGrade(PlayerController.Instance.playerModel.currentBulletGrade);
        }
        else if(playerModel.currentBulletGrade == BulletGrade.Grade2)
        {
            playerModel.currentBulletGrade=BulletGrade.Grade3;
            SwitchBulletGrade(PlayerController.Instance.playerModel.currentBulletGrade);
        }
    }




    private void InitBullet()                                            // 初始化弹夹子弹数，加载对应等级子弹预制体，同时预热对象池
    {
        playerModel.currentBulletGrade = BulletGrade.Grade1;
        playerModel.bulletCapacity = 10;
        playerModel.bulletSpeed = 10;

        playerModel.currentBulletNum = playerModel.bulletCapacity;
        playerModel.shootTimer = -1;
        SwitchBulletGrade(playerModel.currentBulletGrade);
        
    }

    public void DecreseHp(int damage)                              //减少血量
    {
        if (playerModel.isDead)
        {
            return;
        }
        playerModel.currentHp -= damage;
        GameManager.Instance.TriggerImpulseSource(0.1f);
        AudioManager.instance.PlayAudioClip(AudioManager.instance.player_hunt);
        ResManager.Instance.AssetLoadAsync<GameObject>("Damage-Text", (hd) =>
        {
            GameObject prefab = hd.Result;
            GameObject damageText = PoolManager.Instance.GetObjFormPool("damageText", prefab, transform.position, Quaternion.identity, PoolManager.Instance.damageTextPool);
            damageText.GetComponentInChildren<Damage_Text>().ChangeText(damage, Color.red);
        });
        CheckforDead();
        ChangeCurrentHpAction?.Invoke(playerModel.currentHp);
    }
    public void CheckforDead()                                    //检测是否死亡
    {
        if (playerModel.currentHp <= 0)
        {
            playerModel.isDead = true;
            AudioManager.instance.PlayAudioClip(AudioManager.instance.player_die);
            playerView.SetDeadBool(true);
            Invoke("GameOver", 2f);
        }
        else
        {
            playerModel.isDead = false;
            playerView.SetDeadBool(false);
        }

    }
    public void InitPlayerModle(bool isdead,bool islockDead)                       ////初始化玩家信息（当前血量）
    {
        playerModel.level = 0;
        playerModel.hp = 100;
        playerModel.movSpeed = 5;
        playerModel.killNum = 0;

        playerModel.currentHp = playerModel.hp;
        playerModel.isDead = isdead;
        playerModel.deadLock = islockDead;
        playerView.SetDeadBool(false);
        ChangeHpAction?.Invoke(100);
        ChangeCurrentHpAction?.Invoke(playerModel.currentHp);
    }

    public void ResetShootState()
    {
        StopAllCoroutines();
        playerModel.isPressingShoot = false;
        playerModel.isRuningIEnumerator = false;
        playerModel.isReloading = false;
        playerModel.shootTimer = -1;
    }



    public void UpdateChangeMaxHp(int value)
    {
        ChangeHpAction.Invoke(value);
    }

    public void UpdateChangeCurrentHp(int value)
    {
        ChangeCurrentHpAction.Invoke(value);
    }

    public void UpdateChangeBulletCount()
    {
        weaponText.ChangeBulletCount();
    }

    public void UpdateChangeHptext()
    {
        hpText.ChangeText();
    }

    private void GameOver()
    {
        GameManager.Instance.SwitchUI(GameManager.Instance.gameOverStr);
    }
}