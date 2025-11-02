using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;

namespace LeaderboardProject.Services
{
    public interface IRemoteTextureService
    {
        UniTask<Texture2D> GetTextureAsync(string url, CancellationToken token);
    }
}