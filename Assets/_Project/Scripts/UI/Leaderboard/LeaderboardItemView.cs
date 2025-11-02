using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LeaderboardProject.UI.Leaderboard
{
    public class LeaderboardItemView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _nameText;
        [SerializeField] private TextMeshProUGUI _scoreText;
        [SerializeField] private TextMeshProUGUI _rankText;
        [SerializeField] private RawImage _avatarImage;
        [SerializeField] private GameObject _loadingLabel;

        public void SetData(string name, int score, int rank)
        {
            _nameText.text = name;
            _scoreText.text = score.ToString();
            _rankText.text = rank.ToString();
        }

        public void SetAvatar(Texture2D texture)
        {
            _avatarImage.texture = texture;
        }

        public void HideLoading()
        {
            _loadingLabel.SetActive(false);
        }

        public void ShowLoading()
        {
            _loadingLabel.SetActive(true);
        }
    }
}