using Cysharp.Threading.Tasks;
using LeaderboardProject.Infrastructure.Factories;
using LeaderboardProject.Services;
using LeaderboardProject.Services.Leaderboard;
using LeaderboardProject.StaticData;
using SimplePopupManager;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using Zenject;

namespace LeaderboardProject.UI.Leaderboard
{
    public class LeaderboardPopupPresenter : MonoBehaviour, IPopupInitialization
    {
        [SerializeField] private LeaderboardPopupView _popupView;

        private ILeaderboardService _leaderboardService;
        private IPopupService _popupService;
        private ILeaderboardItemFactory _itemFactory;

        [Inject]
        public void Construct(IPopupService popupService,
            ILeaderboardItemFactory itemFactory,
            ILeaderboardService leaderboardService)
        {
            _popupService = popupService;
            _itemFactory = itemFactory;
            _leaderboardService = leaderboardService;
        }

        public Task Init(object param)
        {
            _popupView.ClosePressed += Close;

            PopulateLeaderboardAsync(_popupView.GetCancellationTokenOnDestroy()).Forget();

            return Task.CompletedTask;
        }

        private async UniTask PopulateLeaderboardAsync(CancellationToken token)
        {
            List<LeaderboardEntry> entries = await _leaderboardService.LoadLeaderboardAsync(token);

            await UniTask.WhenAll(entries.Select((entry, index) => CreateAndInitializeItemAsync(entry, index)));
        }

        private async UniTask CreateAndInitializeItemAsync(LeaderboardEntry entry, int index)
        {
            var view = await _itemFactory.CreateViewAsync(entry, _popupView.Content);
            view.transform.SetSiblingIndex(index);

            var presenter = _itemFactory.CreatePresenter(entry, view);
            presenter.InitializeAsync().Forget();
        }

        private void Close()
        {
            _popupService.Close(PopupId.Leaderboard);
        }

        private void OnDestroy()
        {
            _popupView.ClosePressed -= Close;
        }
    }
}