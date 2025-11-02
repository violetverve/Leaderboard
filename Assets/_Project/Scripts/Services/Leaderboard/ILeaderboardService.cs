using Cysharp.Threading.Tasks;
using LeaderboardProject.StaticData;
using System.Collections.Generic;
using System.Threading;

namespace LeaderboardProject.Services.Leaderboard
{
    public interface ILeaderboardService
    {
        UniTask<List<LeaderboardEntry>> LoadLeaderboardAsync(CancellationToken token = default);
    }
}