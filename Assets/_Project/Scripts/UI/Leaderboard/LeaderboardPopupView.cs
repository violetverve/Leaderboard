using System;
using UnityEngine;
using UnityEngine.UI;

namespace LeaderboardProject.UI.Leaderboard
{
    public class LeaderboardPopupView : MonoBehaviour
    {
        [SerializeField] private Transform _content;
        [SerializeField] private Button _closeButton;

        public event Action ClosePressed;
        public Transform Content => _content;

        private void Awake()
        {
            _closeButton.onClick.AddListener(() => ClosePressed?.Invoke());
        }
    }
}