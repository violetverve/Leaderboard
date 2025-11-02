using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace LeaderboardProject.Services.AssetManagement
{
    public interface IAssetProvider
    {
        UniTask<GameObject> InstantiateAddressableAsync(AssetReference assetReference, Transform parent = null);
        UniTask<GameObject> InstantiateAddressableAsync(string key, Transform parent = null);
    }
}