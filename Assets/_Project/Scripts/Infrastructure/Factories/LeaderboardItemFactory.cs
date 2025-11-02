using Cysharp.Threading.Tasks;
using LeaderboardProject.Services.AssetManagement;
using LeaderboardProject.Services.StaticData;
using LeaderboardProject.StaticData;
using LeaderboardProject.UI.Leaderboard;
using UnityEngine;
using Zenject;

namespace LeaderboardProject.Infrastructure.Factories
{
    public class LeaderboardItemFactory : ILeaderboardItemFactory
    {
        private readonly DiContainer _container;
        private readonly IStaticDataService _staticDataService;
        private readonly IAssetProvider _assetProvider;

        public LeaderboardItemFactory(IStaticDataService staticDataService, DiContainer container, IAssetProvider assetProvider)
        {
            _staticDataService = staticDataService;
            _container = container;
            _assetProvider = assetProvider;
        }

        public async UniTask<LeaderboardItemView> CreateViewAsync(LeaderboardEntry entry, Transform parent)
        {
            var config = _staticDataService.ForLeaderboardItem(entry.Type);

            var item = await _assetProvider.InstantiateAddressableAsync(config.PrefabReference, parent);

            return item.GetComponent<LeaderboardItemView>();
        }

        public LeaderboardItemPresenter CreatePresenter(LeaderboardEntry entry, LeaderboardItemView view)
        {
            return _container.Instantiate<LeaderboardItemPresenter>(new object[] { view, entry });
        }
    }
}