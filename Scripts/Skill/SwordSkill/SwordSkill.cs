using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwordSkill : Skill
{
    public int damage;

    private void Start()
    {
        PropManager.instance.skills.Add(this);
    }

    private void OnDestroy()
    {
        PropManager.instance.skills.Remove(this);
    }
}
