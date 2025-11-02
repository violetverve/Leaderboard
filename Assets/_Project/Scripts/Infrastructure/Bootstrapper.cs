using LeaderboardProject.Infrastructure.Factories;
using LeaderboardProject.Services.Leaderboard;
using LeaderboardProject.Services.StaticData;
using UnityEngine;
using Zenject;

namespace LeaderboardProject.Infrastructure
{
    public class Bootstrapper : MonoBehaviour
    {
        private IStaticDataService _staticDataService;
        private ILeaderboardService _leaderboardService;
        private IGameFactory _gameFactory;

        [Inject]
        public void Construct(
            IStaticDataService staticDataService,
            ILeaderboardService leaderboardService,
            IGameFactory gameFactory)
        {
            _staticDataService = staticDataService;
            _leaderboardService = leaderboardService;
            _gameFactory = gameFactory;
        }

        private void Start()
        {
            _staticDataService.LoadLeaderboardItemConfigs();
            _staticDataService.LoadPopupConfigs();
            _gameFactory.CreateHud();
        }
    }
}