using LeaderboardProject.StaticData;
using Newtonsoft.Json;
using System.Collections.Generic;
using UnityEngine;

namespace LeaderboardProject.Services.Leaderboard
{
    public class LeaderboardJsonParser : ILeaderboardParser
    {
        public List<LeaderboardEntry> Parse(string json)
        {
            try
            {
                var wrapper = JsonConvert.DeserializeObject<LeaderboardWrapper>(json);
                return wrapper?.Leaderboard ?? new List<LeaderboardEntry>();
            }
            catch (JsonException e)
            {
                Debug.LogError($"Failed to parse Leaderboard JSON: {e.Message}");
                return new List<LeaderboardEntry>();
            }
        }
    }
}