using System;
using SYBO.Components.Localization.UIIntegration;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class FreeRewardAdBasedShop : ShopWidget
	{
		[SerializeField]
		private RewardedAdWatchingControl _adsWatchingControl;

		[SerializeField]
		private TextMeshProLocalized _headlineText;

		[SerializeField]
		private TextMeshProLocalized _descriptionText;

		public override void BuildElement(ShopWidgetData data, int index = -1, Action<ShopWidget> onUpdateLayout = null)
		{
		}

		protected override void RefreshWidget()
		{
		}

		private void UpdateAd(RewardItemData rwd = null)
		{
		}

		private void UpdateTexts()
		{
		}

		protected override void OnDestroy()
		{
		}
	}
}
