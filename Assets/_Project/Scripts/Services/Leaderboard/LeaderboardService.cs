using Cysharp.Threading.Tasks;
using LeaderboardProject.StaticData;
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace LeaderboardProject.Services.Leaderboard
{
    public class LeaderboardService : ILeaderboardService
    {
        private const string LeaderboardResourcePath = "Leaderboard";
        private readonly IJsonLoader _jsonLoader;
        private readonly ILeaderboardParser _parser;
        private List<LeaderboardEntry> _entries;

        public LeaderboardService(IJsonLoader jsonLoader, ILeaderboardParser parser)
        {
            _jsonLoader = jsonLoader;
            _parser = parser;
        }

        public async UniTask<List<LeaderboardEntry>> LoadLeaderboardAsync(CancellationToken token = default)
        {
            if (_entries != null)
            {
                return _entries;
            }

            try
            {
                string json = await _jsonLoader.LoadJsonAsync(LeaderboardResourcePath, token);
                _entries = _parser.Parse(json);

                var _rankedEntries = AssignRanks(_entries);

                return _rankedEntries;
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to load leaderboard: {e.Message}");
                return new List<LeaderboardEntry>();
            }
        }

        private List<LeaderboardEntry> AssignRanks(List<LeaderboardEntry> entries)
        {
            for (int i = 0; i < entries.Count; i++)
            {
                entries[i].Rank = i + 1;
            }

            return entries;
        }
    }
}
