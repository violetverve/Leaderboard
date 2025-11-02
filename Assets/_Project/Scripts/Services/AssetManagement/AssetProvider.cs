using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace LeaderboardProject.Services.AssetManagement
{
    public class AssetProvider : IAssetProvider
    {
        public async UniTask<GameObject> InstantiateAddressableAsync(AssetReference assetReference, Transform parent = null)
        {
            AsyncOperationHandle<GameObject> handle = Addressables.InstantiateAsync(assetReference, parent);
            await handle.ToUniTask();

            return handle.Result;
        }

        public async UniTask<GameObject> InstantiateAddressableAsync(string key, Transform parent = null)
        {
            AsyncOperationHandle<GameObject> handle = Addressables.InstantiateAsync(key, parent);
            await handle.ToUniTask();

            return handle.Result;
        }
    }
}