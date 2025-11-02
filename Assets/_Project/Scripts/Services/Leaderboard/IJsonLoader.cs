using Cysharp.Threading.Tasks;
using System.Threading;

namespace LeaderboardProject.Services.Leaderboard
{
    public interface IJsonLoader
    {
        UniTask<string> LoadJsonAsync(string path, CancellationToken token = default);
    }
}