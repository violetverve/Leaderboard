using LeaderboardProject.Infrastructure.Factories;
using Zenject;

namespace LeaderboardProject.Infrastructure.Installers
{
    public class FactoriesInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.Bind<ILeaderboardItemFactory>().To<LeaderboardItemFactory>().AsSingle();
            Container.Bind<IGameFactory>().To<GameFactory>().AsSingle();
        }
    }
}