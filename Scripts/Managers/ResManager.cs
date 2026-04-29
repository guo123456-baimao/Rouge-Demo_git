using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class ResManager : MonoBehaviour
{
    public static ResManager Instance { get; private set; }
    public Dictionary<string,CustomAsyncOperationHandle> resDic = new Dictionary<string, CustomAsyncOperationHandle>();          //句柄字典


    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AssetLoadAsync<T>(string assetName,Action<AsyncOperationHandle<T>> callBack)             //单个资源加载
    {
        string keyName =assetName+"_"+typeof(T).Name;                      //资源名+资源类型
        AsyncOperationHandle<T> handle;                                    //异步操作句柄

        //如果资源已加载成功过了
        if (resDic.ContainsKey(keyName))
        {
            handle = resDic[keyName].handle.Convert<T>();                      //获取已加载资源的句柄
            resDic[keyName].referenceCount++;                                  //增加引用计数

            if (handle.IsDone)                                  // 已经完成,直接回调
                callBack?.Invoke(handle);
            else                                                // 未完成,等加载完再回调
                handle.Completed += (hd) => callBack?.Invoke(hd);
            return;
        }

        //如果资源未加载成功过，开始加载
        handle=Addressables.LoadAssetAsync<T>(assetName);
        handle.Completed += (hd) =>
        {
            if (hd.Status == AsyncOperationStatus.Succeeded)                      //如果加载成功
            {
                callBack?.Invoke(hd);                     
                 if (resDic.ContainsKey(keyName))
                {
                    // 如果其他并发加载已经添加过，增量引用计数
                    resDic[keyName].referenceCount++;
                }
                else
                {
                    resDic.Add(keyName, new CustomAsyncOperationHandle() { handle = hd, referenceCount = 1 });
                }
            }
            else                                                                  //如果加载失败
            {
                Debug.LogError($"资源加载失败：{keyName}");
                if (resDic.ContainsKey(keyName))
                {
                    resDic.Remove(keyName);                      //从字典中移除失败的资源
                }
            }
        };
    }

    public void Release<T>(string name)                                                               //释放指定资源
    {
        string keyName = name + "_" + typeof(T).Name;

        if (resDic.ContainsKey(keyName))
        {
            resDic[keyName].referenceCount--;                      //减少引用计数
            if (resDic[keyName].referenceCount == 0)
            {
                AsyncOperationHandle<T> handle = resDic[keyName].handle.Convert<T>();
                Addressables.Release(handle);                       //释放资源
                resDic.Remove(keyName);                             //从字典中移除资源
            }

        }
    }

    public void ReleaseAll()                                                                                 //释放所有资源
    {
        foreach (var kvp in resDic)
        {
            Addressables.Release(kvp.Value.handle);                      //释放所有资源
        }
        resDic.Clear();                                                     //清空字典
        Debug.Log("所有资源已释放");
    }

}
