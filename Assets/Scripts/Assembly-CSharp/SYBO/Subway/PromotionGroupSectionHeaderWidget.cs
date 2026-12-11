using System;
using System.Collections.Generic;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class PromotionGroupSectionHeaderWidget : SectionHeaderWidget
	{
		private const string CountDownTextKey = "ui.eventShop.endsIn";

		[SerializeField]
		private UITimeUpdater _timeIndicator;

		[SerializeField]
		private GameObject _timerContainerRoot;

		[SerializeField]
		private GameObject _expiredOffersRoot;

		[SerializeField]
		private GameObject _titleGroup;

		[SerializeField]
		private bool _showExpiredWhenAllAreOwned;

		private List<DateTime> _expirationTimes;

		private DateTime _currentExpirationTime;

		protected override void RefreshWidget()
		{
		}

		private void UpdateExpirationTime()
		{
		}

		private DateTime GetOffersExpiration()
		{
			return default;
		}

		private void RefreshExpirationVisuals(bool expired)
		{
		}

		public override bool ShouldShowWidget(ShopWidgetData data)
		{
			return false;
		}

		private DateTime GetCurrentEndTime(ScheduledPromotionData promotionData)
		{
			return default;
		}
	}
}
