using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.Networking;

namespace LeaderboardProject.Services
{
    public class RemoteTextureService : IRemoteTextureService
    {
        private readonly Dictionary<string, Texture2D> _cache = new();

        public async UniTask<Texture2D> GetTextureAsync(string url, CancellationToken token)
        {
            if (_cache.TryGetValue(url, out var cached))
            {
                return cached;
            }

            using var request = UnityWebRequestTexture.GetTexture(url);

            await request.SendWebRequest().ToUniTask(cancellationToken: token);

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogWarning($"Failed to load texture {url}: {request.error}");
                return null;
            }

            var tex = DownloadHandlerTexture.GetContent(request);
            _cache[url] = tex;
            return tex;
        }
    }
}