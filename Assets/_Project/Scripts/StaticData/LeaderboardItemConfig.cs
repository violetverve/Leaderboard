using UnityEngine.AddressableAssets;

namespace LeaderboardProject.StaticData
{
    [System.Serializable]
    public class LeaderboardItemConfig
    {
        public LeaderboardItemType Type;
        public AssetReference PrefabReference;
    }
}