using UI.Generic.Layout;
using UI.Popups.CloudSaveAdvancedComparisonPopupInternal;
using UnityEngine;

namespace UI.Popups
{
	public class CloudSaveAdvancedComparisonPopup : UIPopup
	{
		[SerializeField]
		private UILabel _localHeadline;

		[SerializeField]
		private UILabel _onlineHeadline;

		[SerializeField]
		private UISprite _headerBackground;

		[SerializeField]
		private UISprite _contentBackground;

		[SerializeField]
		private UISprite _localBannerBackground;

		[SerializeField]
		private UISprite _onlineBannerBackground;

		[SerializeField]
		private CloudSaveAdvancedComparisonRow _comparisonRowPrefab;

		[SerializeField]
		private Layout _rowLayout;

		protected override float screenOffset => 0f;

		protected override void Init()
		{
		}

		protected override void Show()
		{
		}

		private void SetupBasic()
		{
		}

		private void SetupComparison()
		{
		}
	}
}
