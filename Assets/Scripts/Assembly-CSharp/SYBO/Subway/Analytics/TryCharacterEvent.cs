using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Analytics
{
	public class TryCharacterEvent : TryItemEvent
	{
		private const string CharacterOffered = "character_offered";

		private const string CharacterClaimed = "character_claimed";

		public TryCharacterEvent()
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
