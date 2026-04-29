using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeepRotarion : MonoBehaviour
{
    private void LateUpdate()
    {
        transform.rotation=Quaternion.identity;
    }
}
