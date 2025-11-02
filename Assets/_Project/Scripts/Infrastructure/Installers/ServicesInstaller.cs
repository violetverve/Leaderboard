using LeaderboardProject.Services;
using LeaderboardProject.Services.Leaderboard;
using LeaderboardProject.Services.StaticData;
using LeaderboardProject.Services.AssetManagement;
using SimplePopupManager;
using Zenject;

namespace LeaderboardProject.Infrastructure.Installers
{
    public class ServicesInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.Bind<IStaticDataService>().To<StaticDataService>().AsSingle();
            Container.Bind<IAssetProvider>().To<AssetProvider>().AsSingle();
            Container.Bind<IRemoteTextureService>().To<RemoteTextureService>().AsSingle();
            Container.Bind<IJsonLoader>().To<JsonLoader>().AsSingle();
            Container.Bind<ILeaderboardParser>().To<LeaderboardJsonParser>().AsSingle();
            Container.Bind<ILeaderboardService>().To<LeaderboardService>().AsSingle();
            Container.Bind<IPopupManagerService>().To<PopupManagerServiceService>().AsSingle();
            Container.Bind<IPopupService>().To<PopupService>().AsSingle();
        }
    }
}