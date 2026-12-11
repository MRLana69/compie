using UI.Generic.Layout;
using UnityEngine;

namespace UI.Popups
{
	public class PrizeSMBPopup : UIPopup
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
		private UILabel _scoreLabel;

		[SerializeField]
		private UILabel _trophiesLabel;

		[SerializeField]
		private UILabel _amountOfCoinsLabel;

		[SerializeField]
		private UILabel _specialLabel;

		[SerializeField]
		private UILabel _headstartsLabel;

		[SerializeField]
		private UILabel _upToBoardsLabel;

		[SerializeField]
		private UILabel _coinsLabel;

		[SerializeField]
		private UILabel _commonLabel;

		[SerializeField]
		private GameObject _defaultJackpotElements;

		[SerializeField]
		private GameObject _megaJackpotElements;

		[SerializeField]
		private UILabel _superLabel;

		[SerializeField]
		private UILabel _jackpotLabel;

		[SerializeField]
		private UILabel _coinsTitleLabel;

		[SerializeField]
		private Layout _defaultJackpotLayout;

		[SerializeField]
		private UILabel _newSuperTitleLabel;

		[SerializeField]
		private UILabel _newJackpotTitleLabel;

		[SerializeField]
		private UILabel _oldJackpotLabel;

		[SerializeField]
		private UILabel _newJackpotLabel;

		[SerializeField]
		private Layout _megaJackpotLayout;

		[SerializeField]
		private UISprite _lineThrough;

		[SerializeField]
		private UISprite _lineThroughShadow;

		private const int LINETHROUGH_WIDTH_PADDING = 4;

		private const float LINETHROUGH_Y_OFFSET = -1f;

		protected override float screenOffset => 0f;

		public override string GetFlurryName()
		{
			return null;
		}

		protected override void Init()
		{
		}

		protected override void Show()
		{
		}

		protected override void Hide()
		{
		}

		public override bool ShouldShowTopBar()
		{
			return false;
		}

		private void SetJackpotLabels()
		{
		}
	}
}
