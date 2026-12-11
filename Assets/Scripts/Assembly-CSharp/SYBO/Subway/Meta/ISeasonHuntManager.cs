using System;

namespace SYBO.Subway.Meta
{
	public interface ISeasonHuntManager
	{
		void SkipCurrentTier(Action<PurchaseEventData> purchaseCallback);
	}
}
