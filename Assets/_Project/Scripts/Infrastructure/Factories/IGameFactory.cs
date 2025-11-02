using Cysharp.Threading.Tasks;
using UnityEngine;

namespace LeaderboardProject.Infrastructure.Factories
{
    public interface IGameFactory
    {
        UniTask<GameObject> CreateHud();
    }
}