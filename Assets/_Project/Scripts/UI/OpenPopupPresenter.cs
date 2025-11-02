using LeaderboardProject.Services;
using LeaderboardProject.StaticData;

public class OpenPopupButtonPresenter
{
    private readonly OpenPopupButtonView _view;
    private readonly IPopupService _popupService;

    public OpenPopupButtonPresenter(OpenPopupButtonView view, IPopupService popupService)
    {
        _view = view;
        _popupService = popupService;

        _view.Clicked += OnClicked;
    }

    private void OnClicked(PopupId id)
    {
        _popupService.Open(id);
    }

    public void Dispose()
    {
        _view.Clicked -= OnClicked;
    }
}
