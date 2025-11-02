using LeaderboardProject.StaticData;
using System;
using UnityEngine;
using UnityEngine.UI;

public class OpenPopupButtonView : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private PopupId _popupId;

    public event Action<PopupId> Clicked;

    private void Awake()
    {
        _button.onClick.AddListener(OnClick);
    }

    private void OnClick()
    {
        Clicked?.Invoke(_popupId);
    }

    private void OnDestroy()
    {
        _button.onClick.RemoveListener(OnClick);
    }
}
