using Cysharp.Threading.Tasks;
using LeaderboardProject.StaticData;
using LeaderboardProject.UI.Leaderboard;
using UnityEngine;

namespace LeaderboardProject.Infrastructure.Factories
{
    public interface ILeaderboardItemFactory
    {
        LeaderboardItemPresenter CreatePresenter(LeaderboardEntry entry, LeaderboardItemView view);
        UniTask<LeaderboardItemView> CreateViewAsync(LeaderboardEntry entry, Transform parent);
    }
}