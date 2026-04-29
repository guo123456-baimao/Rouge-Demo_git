using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkeletonFactory :EnemyFactory
{
    private void Awake()
    {
        ResManager.Instance.AssetLoadAsync<GameObject>("Skeleton", (handel) =>
        {
            GameObject enemyPrefab=handel.Result;
            PoolManager.Instance.PreWarmPool("Skeleton",enemyPrefab,preWarmCount,PoolManager.Instance.skeletonPool);
        });
    }

    private void Start()
    {
        GenerateEnemys(genrateAount);
    }


    public override void GenerateEnemys(int count)                       //指定区域内随机生成敌人
    {
        for (int i = 0; i <count ; i++)
        {
            Bounds bounds =spawnArea.bounds;

            bool findPos = false;
            Vector2 pos = Vector2.zero;

            for (int j = 0; j < 30; j++)
            {

                float x = Random.Range(bounds.min.x,bounds.max.x);
                float y = Random.Range(bounds.min.y,bounds.max.y);

                Vector2 spawnPos=new Vector2(x,y);

                Collider2D hit = Physics2D.OverlapCircle(spawnPos,wallCheckPadius,wall);
                if (hit == null)
                {
                    findPos = true;
                    pos = spawnPos;
                    break;
                }
            }
            if (findPos==true)
            {
                ResManager.Instance.AssetLoadAsync<GameObject>("Skeleton", (handel) =>
                {
                    GameObject enemyPrefab = handel.Result;
                    PoolManager.Instance.GetObjFormPool("Skeleton",enemyPrefab,pos,Quaternion.identity,PoolManager.Instance.skeletonPool);                 
                });
            }
            else
            {
                Debug.Log("多次尝试，找不到位置生成");
            }
            
        }

    }
}
