using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PoolManager : MonoBehaviour
{
    public static PoolManager Instance;
    private Dictionary<string,Stack<GameObject>> poolDic = new Dictionary<string,Stack<GameObject>>();
    public Transform bulletPool;
    public Transform skeletonPool;
    public Transform damageTextPool;
    public Transform thunderPool;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
            Destroy(gameObject);
    }



    public GameObject GetObjFormPool(string prefabName,GameObject prefab,Vector3 position,Quaternion rotation,Transform parent)                         //从对象池中获取对象
    {
        GameObject targetObj = null;

        if (!poolDic.ContainsKey(prefabName))                      //如果对象池中没有指定对象
        {
            poolDic.Add(prefabName, new Stack<GameObject>());       //创建一个新的对象池
        }

        if (poolDic[prefabName].Count > 0)
        {
            targetObj = poolDic[prefabName].Pop();                      //从对象池中取出一个对象
            targetObj.transform.position = position;                      //设置对象位置
            targetObj.transform.rotation = rotation;                      //设置对象旋转
            targetObj.SetActive(true);
            return targetObj;
        }
        else                                                         //如果池中没有可用对象了
        {
            PreWarmPool(prefabName, prefab, 5,parent);                      //预热对象池，创建一些对象
            targetObj = poolDic[prefabName].Pop();
            targetObj.transform.position = position;
            targetObj.transform.rotation = rotation;
            targetObj.SetActive(true);
            return targetObj;
        }

    }

    public void RecycleObjToPool(string prefabName,GameObject targetObj)                                    //回收对象到对象池
    {
        if (targetObj==null||!targetObj.activeSelf)                        //如果目标为空或已回收或不在对象池中
        {
            return;
        }
        if (!poolDic.ContainsKey(prefabName))
        {
            poolDic.Add(prefabName, new Stack<GameObject>());
        }
        if (poolDic.ContainsKey(prefabName))
        {
            poolDic[prefabName].Push(targetObj);
            targetObj.SetActive(false);
        }
    }


    public void PreWarmPool(string prefabName, GameObject prefab, int count,Transform parent)                        //池预热
    {

        if (!poolDic.ContainsKey(prefabName))                      //如果对象池中没有指定对象
        {
            poolDic.Add(prefabName, new Stack<GameObject>());       //创建一个新的对象池
        }
        if (poolDic.ContainsKey(prefabName))                       
        {
            for (int i = 0; i < count; i++)
            {
                GameObject obj = Instantiate(prefab);
                poolDic[prefabName].Push(obj);
                obj.SetActive(false);
                obj.transform.SetParent(parent);
            }
        }

    }

    public void ClearPool(string prefabName)
    {
        if (poolDic.ContainsKey(prefabName))
        {
            while (poolDic[prefabName].Count>0)
            {
                Destroy(poolDic[prefabName].Pop());
            }
            poolDic.Remove(prefabName);
        }
        
    }


}
