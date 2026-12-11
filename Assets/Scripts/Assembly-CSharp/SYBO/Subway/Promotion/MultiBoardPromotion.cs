using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using SYBO.Common;
using UI.Screens.StoreScreenInternal;
using UnityEngine;

namespace SYBO.Subway.Promotion
{
	public class MultiBoardPromotion : PromotionDefinition
	{
		[SerializeField]
		private string _titleId;

		[SerializeField]
		private string _subtitleId;

		[SerializeField]
		private SerializableDate _serializedStartDate;

		[SerializeField]
		private SerializableDate _serializedExpireDate;

		[SerializeField]
		private MultiBoardBundlePromotionEntry _entry1;

		[SerializeField]
		private MultiBoardBundlePromotionEntry _entry2;

		[SerializeField]
		private MultiBoardBundlePromotionEntry _entry3;

		[SerializeField]
		private List<StoreEventContainerPayload> _shopEntries;

		private DateTime _startDate;

		private DateTime _expireDate;

		public override string PopupId => null;

		public override string TitleId => null;

		public override string SubtitleId => null;

		public override DateTime StartTime => default;

		public override DateTime ExpireTime => default;

		public List<StoreEventContainerPayload> ShopEntries => null;

		public ReadOnlyCollection<MultiBoardBundlePromotionEntry> AllEntries => null;

		public override string GetPurchaseFailureFlurryEventValue()
		{
			return null;
		}

		public override string GetPurchaseSuccessFlurryEventValue()
		{
			return null;
		}

		public override bool ShouldTrackPopupCloseFlurryEvent()
		{
			return false;
		}
	}
}
