using UI.Generic.Layout;
using UnityEngine;

namespace UI.Popups
{
	public class PrizeMMBPopup : UIPopup
	{
		[SerializeField]
		private UILabel _titleLabel;

		[SerializeField]
		private UILabel _subtitleLabel;

		[SerializeField]
		private Layout _subtitleLayout;

		[SerializeField]
		private UILabel _rareLabel;

		[SerializeField]
		private UILabel _keyLabel;

		[SerializeField]
		private UILabel _scoreBoosterLabel;

		[SerializeField]
		private UILabel _commonLabel;

		[SerializeField]
		private UILabel _boardsLabel;

		[SerializeField]
		private UILabel _coinsLabel;

		protected override float screenOffset => 0f;

		public override bool ShouldShowTopBar()
		{
			return false;
		}

		protected override void Init()
		{
		}
	}
}
