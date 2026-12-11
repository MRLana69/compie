using SYBO.Components.UI;
using SYBO.Subway.Meta;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class LeaderboardsScoreWidget : ScoreWidget<LeaderboardMetaPlayer>
	{
		private const string FriendRunKey = "ui.friends.runs";

		[SerializeField]
		private TMP_Text _playerPositionText;

		[SerializeField]
		private Image _positionBackground;

		[SerializeField]
		private GameObject _collectButton;

		[SerializeField]
		private ProgressBar _playerRunProgressBar;

		[SerializeField]
		private TMP_Text _playerRunProgressBarLabel;

		private FriendMetaPlayer _friendMetaPlayer;

		public override void BuildWidget(LeaderboardMetaPlayer metaPlayer, int position)
		{
		}

		protected override void SetBackgroundColor(Color backgroundColor)
		{
		}

		protected override void SetTextColor(Color textColor)
		{
		}

		public void CollectFriendRunReward()
		{
		}

		private void UpdateFriendCollect()
		{
		}
	}
}
