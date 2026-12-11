using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[ValidatableData]
	public class PopupData
	{
		[Required]
		public int PopupIntervalSeconds;

		[Required]
		public int MaxPopupsPerTime;

		public PopupEntry[] PreInterstitialPopups;

		public PopupEntry[] PostInterstitialPopups;

		public PopupEntry[] EndRunPopups;

		public CrossPromotionPopupEntry[] CrossPromotionPopups;

		public PopupEntry GetForType(PopupType type)
		{
			return null;
		}

		public PopupEntry GetForTypeAndPlacement(PopupType type, PopupPlacement placement)
		{
			return null;
		}
	}
}
