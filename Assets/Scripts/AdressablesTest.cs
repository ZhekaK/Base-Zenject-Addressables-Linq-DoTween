using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class AdressablesTest : IDisposable
{
    private List<AsyncOperationHandle<GameObject>> _handles = new();

    public async Task<GameObject> RequestObject(string key)
    {
        var handle = Addressables.LoadAssetAsync<GameObject>(key);

        await handle.Task;

        if(handle.Status != AsyncOperationStatus.Succeeded)
        {
            Debug.LogError("Ошибка загрузки");
            return null;
        }

        _handles.Add(handle);
        return handle.Result;
    }

    public async Task<GameObject> RequestSpawnObject(AssetReferenceGameObject obj, Vector3 pos)
    {
        var handle = obj.InstantiateAsync(pos, Quaternion.identity);

        await handle.Task;

        if(handle.Status != AsyncOperationStatus.Succeeded)
        {
            Debug.LogError("Ошибка загрузки");
            return null;
        }
        _handles.Add(handle);
        return handle.Result;
    }
    public void DestroyObject(GameObject obj)
    {
        Addressables.ReleaseInstance(obj);
    }

    public void Dispose()
    {
        foreach (var handle in _handles)
            if(handle.IsValid()) 
                handle.Release(); 

        _handles.Clear();
    }
}
