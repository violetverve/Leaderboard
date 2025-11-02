using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using LeaderboardProject.StaticData;

namespace LeaderboardProject.Services.StaticData
{
    public class StaticDataService : IStaticDataService
    {
        private const string PopupStaticDataPath = "StaticData/PopupStaticData";
        private const string LeaderboardItemStaticDataPath = "StaticData/LeaderboardItemStaticData";

        private Dictionary<LeaderboardItemType, LeaderboardItemConfig> _leaderboardItemConfigs;
        private Dictionary<PopupId, PopupConfig> _popupConfigs;

        public void LoadLeaderboardItemConfigs()
        {
            _leaderboardItemConfigs = Resources
              .Load<LeaderboardItemStaticData>(LeaderboardItemStaticDataPath)
              .LeaderboardItems.ToDictionary(x => x.Type, x => x);
        }

        public void LoadPopupConfigs()
        {
            _popupConfigs = Resources
                .Load<PopupStaticData>(PopupStaticDataPath)
                .Popups.ToDictionary(x => x.PopupId, x => x);
        }

        public LeaderboardItemConfig ForLeaderboardItem(LeaderboardItemType type)
        {
            return _leaderboardItemConfigs.TryGetValue(type, out var config) ? config : null;
        }

        public PopupConfig ForPopup(PopupId id)
        {
            return _popupConfigs.TryGetValue(id, out var config) ? config : null;
        }
    }
}