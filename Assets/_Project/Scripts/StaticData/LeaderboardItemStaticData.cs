using System.Collections.Generic;
using UnityEngine;

namespace LeaderboardProject.StaticData
{
    [CreateAssetMenu(fileName = "Static Data/Leaderboard Item Static Data", menuName = "LeaderboardItemStaticData")]
    public class LeaderboardItemStaticData : ScriptableObject
    {
        public List<LeaderboardItemConfig> LeaderboardItems;
    }
}