using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Analytics
{
	public class TryBoardEvent : TryItemEvent
	{
		private const string BoardOffered = "board_offered";

		private const string BoardClaimed = "board_claimed";

		public TryBoardEvent()
			: base(null, null, null)
		{
		}

		protected override string GetOfferedItem(ProductData product)
		{
			return null;
		}

		protected override string GetPopupId(bool isPurchasePopup)
		{
			return null;
		}
	}
}
