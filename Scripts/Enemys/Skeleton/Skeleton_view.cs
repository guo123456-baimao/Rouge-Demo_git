using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Skeleton_view :Enemy_View
{
    private void Awake()
    {
        anim = GetComponent<Animator>();
    }

}
