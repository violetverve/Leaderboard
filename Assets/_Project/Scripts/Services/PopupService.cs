using LeaderboardProject.Services.StaticData;
using LeaderboardProject.StaticData;
using SimplePopupManager;

namespace LeaderboardProject.Services
{
    public class PopupService : IPopupService
    {
        private readonly IPopupManagerService _popupManager;
        private readonly IStaticDataService _staticData;

        public PopupService(IPopupManagerService popupManager, IStaticDataService staticData)
        {
            _popupManager = popupManager;
            _staticData = staticData;
        }

        public void Open(PopupId id, object context = null)
        {
            var config = _staticData.ForPopup(id);

            _popupManager.OpenPopup(config.AddressableKey, context);
        }

        public void Close(PopupId id)
        {
            var config = _staticData.ForPopup(id);

            _popupManager.ClosePopup(config.AddressableKey);
        }
    }
}