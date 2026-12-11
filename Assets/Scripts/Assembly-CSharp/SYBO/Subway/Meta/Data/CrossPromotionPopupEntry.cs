using System;
using SYBO.Components.Json;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class CrossPromotionPopupEntry : PopupEntry
	{
		[Required]
		[JsonKey]
		public string Id;

		[Required]
		public string CreativeId;

		[Required]
		public string TimeSlot;

		[Required]
		public string[] Placements;

		public int Priority;

		public HomeButtonPromotionDisplayData DisplayData;

		public string AssociatedPromotion;

		[Required]
		public LinkData LinkData;

		public RewardItemData Reward;

		public int MaxRewardClaims;

		public string HeadlineKey;

		public string BodyTextKey;

		public string ButtonTextKey;

		public string ExternalVideoURL;

		public string InternalVideoURL;

		public string AddressableVideoKey;

		public string ExternalImageURL;

		public string AddressableImageKey;

		public string VideoPreviewImageURL;

		public string VideoPreviewImageKey;

		public bool AutoPlay;

		public bool AllowReplay;

		public int AspectRatioWidth;

		public int AspectRatioHeight;

		public bool IsMainMenuButton;

		public bool IsVideo => false;

		public bool IsAddressableVideo => false;

		public bool IsStreamingAssetsVideo => false;

		public bool IsImage => false;

		public bool IsAddressableImage => false;
	}
}
