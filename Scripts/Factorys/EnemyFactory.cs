using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class EnemyFactory : MonoBehaviour
{
    public BoxCollider2D spawnArea;
    public LayerMask wall;
    public float wallCheckPadius;
    public int preWarmCount;
    public int genrateAount;
    public abstract void GenerateEnemys(int count);
}
