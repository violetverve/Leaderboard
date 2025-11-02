using LeaderboardProject.StaticData;

namespace LeaderboardProject.Services
{
    public interface IPopupService
    {
        void Close(PopupId id);
        void Open(PopupId id, object context = null);
    }
}