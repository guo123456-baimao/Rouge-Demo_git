using UnityEngine;

public class DashSkill : Skill
{
    public KeyCode dash=KeyCode.LeftShift;
    public float dashSpeed;

    public float dashCooldownTime;                          //技能冷却
    private float dashCoolDownDuration;

    public float canDashTime;                               //可瞬移时间
    private float canDashDuration;

    private void Start()
    {
        PropManager.instance.skills.Add(this);  
    }

    private void OnDestroy()
    {
        PropManager.instance.skills.Remove(this);
    }

    private void Update()
    {
        if (canUse)
        {
            // 冷却计时
            if (dashCoolDownDuration > 0)
                dashCoolDownDuration -= Time.deltaTime;

            // 瞬移持续计时
            if (canDashDuration > 0)
            {
                canDashDuration -= Time.deltaTime;
            }
            else
            {
                // 瞬移结束 → 恢复速度
                if (PlayerController.Instance.rb.velocity.x != 0)
                {
                    PlayerController.Instance.rb.velocity = PlayerController.Instance.playerModel.movDir * PlayerController.Instance.playerModel.movSpeed;
                }
            }

            // 瞬移触发
            if (Input.GetKeyDown(dash) && dashCoolDownDuration <= 0)
            {
                // 立刻设置瞬移速度
                PlayerController.Instance.rb.velocity = PlayerController.Instance.playerModel.aimDir * dashSpeed;

                // 开启瞬移持续时间
                canDashDuration = canDashTime;

                // 重置冷却
                dashCoolDownDuration = dashCooldownTime;
            }
        }
    }
}