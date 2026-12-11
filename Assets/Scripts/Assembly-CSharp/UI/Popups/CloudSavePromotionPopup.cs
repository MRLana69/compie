using JetBrains.Annotations;
using UI.Generic.Layout;
using UnityEngine;

namespace UI.Popups
{
	public class CloudSavePromotionPopup : UIPopup
	{
		private const float SLIDEIN_DELAY = 0.5f;

		[SerializeField]
		private CloudSaveProgressCell _cellPrefab;

		[SerializeField]
		private Layout _cellLayout;

		[SerializeField]
		private UILabel _headline;

		[SerializeField]
		private UILabel _subline;

		[SerializeField]
		private UILabel _bannerTopLabel;

		[SerializeField]
		private UILabel _bannerBottomLabel;

		[SerializeField]
		private UILabel _subtext;

		[SerializeField]
		private UILabel _buttonLabel;

		[SerializeField]
		private UISprite _banner;

		[SerializeField]
		private UITexture _skyline;

		protected override float screenOffset => 0f;

		protected override void Init()
		{
		}

		protected override void Show()
		{
		}

		protected override void Hide()
		{
		}

		private void SetupBasic()
		{
		}

		private void SetupConflict()
		{
		}

		[UsedImplicitly]
		public void MoreInformationClicked()
		{
		}

		[UsedImplicitly]
		public void ButtonClicked()
		{
		}
	}
}
