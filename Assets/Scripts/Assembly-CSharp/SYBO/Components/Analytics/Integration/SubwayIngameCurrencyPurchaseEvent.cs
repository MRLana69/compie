using InApp;
using UnityEngine;

namespace SYBO.Components.Analytics.Integration
{
	public class SubwayIngameCurrencyPurchaseEvent : SubwayPurchaseEvent
	{
		[SerializeField]
		public readonly string CurrencyType;

		[SerializeField]
		public readonly long CurrencyDelta;

		[SerializeField]
		public readonly long CurrencyBalanceAfter;

		public override string EventName => null;

		public SubwayIngameCurrencyPurchaseEvent(string itemTitleId, InAppItemModel.ItemType itemType, long purchaseId, string menusBefore, int? gameNumberOrNull, InGameCurrencyType currencyType, long currencyDelta, long currencyBalanceAfter)
			: base(null, InAppItemModel.ItemType.Undefined, 0L, null, null)
		{
		}

		public override string ToString()
		{
			return null;
		}
	}
}
