using LeaderboardProject.StaticData;
using System.Collections.Generic;

namespace LeaderboardProject.Services.Leaderboard
{
    public interface ILeaderboardParser
    {
        List<LeaderboardEntry> Parse(string json);
    }
}