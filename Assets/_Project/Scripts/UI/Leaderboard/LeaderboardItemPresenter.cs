using LeaderboardProject.Services;
using LeaderboardProject.StaticData;
using Cysharp.Threading.Tasks;

namespace LeaderboardProject.UI.Leaderboard
{
    public class LeaderboardItemPresenter
    {
        private readonly LeaderboardItemView _view;
        private readonly LeaderboardEntry _entry;
        private readonly IRemoteTextureService _textureService;

        public LeaderboardItemPresenter(LeaderboardItemView view, LeaderboardEntry entry, IRemoteTextureService textureService)
        {
            _view = view;
            _entry = entry;
            _textureService = textureService;
        }

        public async UniTask InitializeAsync()
        {
            _view.SetData(_entry.Name, _entry.Score, _entry.Rank);
            _view.ShowLoading();

            var avatar = await _textureService.GetTextureAsync(_entry.Avatar, _view.GetCancellationTokenOnDestroy());
            _view.SetAvatar(avatar);
            _view.HideLoading();
        }
    }
}