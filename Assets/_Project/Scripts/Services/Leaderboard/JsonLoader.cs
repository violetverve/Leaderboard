using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;

namespace LeaderboardProject.Services.Leaderboard
{
    public class JsonLoader : IJsonLoader
    {
        public async UniTask<string> LoadJsonAsync(string path, CancellationToken token = default)
        {
            var request = Resources.LoadAsync<TextAsset>(path);
            await request.ToUniTask(cancellationToken: token);

            if (request.asset is not TextAsset json)
            {
                Debug.LogError($"JSON not found at Resources/{path}");
                return string.Empty;
            }

            return json.text;
        }
    }
}
