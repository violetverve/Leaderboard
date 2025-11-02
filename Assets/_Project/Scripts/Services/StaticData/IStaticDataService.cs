using LeaderboardProject.StaticData;

namespace LeaderboardProject.Services.StaticData
{
    public interface IStaticDataService
    {
        LeaderboardItemConfig ForLeaderboardItem(LeaderboardItemType type);
        PopupConfig ForPopup(PopupId id);
        void LoadLeaderboardItemConfigs();
        void LoadPopupConfigs();
    }
}