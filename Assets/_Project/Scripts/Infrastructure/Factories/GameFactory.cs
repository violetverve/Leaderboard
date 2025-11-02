using Cysharp.Threading.Tasks;
using LeaderboardProject.Services.AssetManagement;
using UnityEngine;
using Zenject;

namespace LeaderboardProject.Infrastructure.Factories
{
    public class GameFactory : IGameFactory
    {
        private readonly DiContainer _container;
        private readonly IAssetProvider _assetProvider;

        public GameFactory(DiContainer container, IAssetProvider assetProvider)
        {
            _container = container;
            _assetProvider = assetProvider;
        }

        public async UniTask<GameObject> CreateHud()
        {
            var hud = await _assetProvider.InstantiateAddressableAsync(AssetKey.HudKey);

            _container.InjectGameObject(hud);

            OpenPopupButtonView[] buttonViews = hud.GetComponentsInChildren<OpenPopupButtonView>();

            foreach (var buttonView in buttonViews)
            {
                _container.Instantiate<OpenPopupButtonPresenter>(new object[] { buttonView });
            }

            return hud;
        }
    }
}