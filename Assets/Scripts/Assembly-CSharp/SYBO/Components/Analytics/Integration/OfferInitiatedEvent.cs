using InApp;
using UnityEngine;

namespace SYBO.Components.Analytics.Integration
{
	public class OfferInitiatedEvent : SubwayBaseSessionEvent
	{
		[SerializeField]
		public readonly long OfferId;

		[SerializeField]
		public readonly string OfferType;

		[SerializeField]
		public readonly string OfferTitle;

		[SerializeField]
		public readonly int OfferItemAmount;

		[SerializeField]
		public readonly string ItemTitleId;

		[SerializeField]
		public readonly int ItemType;

		public override string EventName => null;

		public OfferInitiatedEvent(long offerId, string offerType, string offerTitle, int offerItemAmount, string itemTitleId, InAppItemModel.ItemType itemType)
		{
		}
	}
}
