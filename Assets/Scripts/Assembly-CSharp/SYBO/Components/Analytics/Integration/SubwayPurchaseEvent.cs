using InApp;
using UnityEngine;

namespace SYBO.Components.Analytics.Integration
{
	public abstract class SubwayPurchaseEvent : SubwayBaseSessionEvent
	{
		[SerializeField]
		public readonly long PurchaseId;

		[SerializeField]
		public readonly string MenusBefore;

		[SerializeField]
		public readonly int? GameNumberOrNull;

		[SerializeField]
		public readonly string ItemTitleId;

		[SerializeField]
		public readonly int ItemType;

		public SubwayPurchaseEvent(string itemTitleId, InAppItemModel.ItemType itemType, long purchaseId, string menusBefore, int? gameNumberOrNull)
		{
		}
	}
}
