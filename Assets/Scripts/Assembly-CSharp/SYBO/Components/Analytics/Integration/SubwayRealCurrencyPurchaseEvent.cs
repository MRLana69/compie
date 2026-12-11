using InApp;
using UnityEngine;

namespace SYBO.Components.Analytics.Integration
{
	public class SubwayRealCurrencyPurchaseEvent : SubwayPurchaseEvent
	{
		[SerializeField]
		public readonly string Vendor;

		[SerializeField]
		public readonly float LocalCurrencyPrice;

		public override string EventName => null;

		public SubwayRealCurrencyPurchaseEvent(string itemTitleId, InAppItemModel.ItemType itemType, long purchaseId, string menusBefore, int? gameNumberOrNull, string vendor, float localCurrencyPrice)
			: base(null, InAppItemModel.ItemType.Undefined, 0L, null, null)
		{
		}
	}
}
