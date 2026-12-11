using UnityEngine;

namespace SYBO.Components.Analytics.Integration
{
	public class UnsampledIngameCurrencyPurchasesEvent : SubwayBaseSessionEvent
	{
		[SerializeField]
		public readonly string ItemTitleId;

		[SerializeField]
		public readonly int Amount;

		public override string EventName => null;

		public UnsampledIngameCurrencyPurchasesEvent(string itemTitleId, int amount)
		{
		}
	}
}
