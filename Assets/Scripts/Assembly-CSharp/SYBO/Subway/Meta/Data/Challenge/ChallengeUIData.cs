using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta.Data.Challenge
{
	[Serializable]
	public class ChallengeUIData
	{
		[DataMember]
		public int Order;

		[DataMember]
		public string HeaderColorSchema;

		[DataMember]
		public string PopupTitleKey;

		[DataMember]
		public string HeaderTitleKey;

		[DataMember]
		public string HeaderSubTitleKey;

		[DataMember]
		public string PopupSprite;

		[DataMember]
		public string HeaderSprite;

		[DataMember]
		public string TabTitleKey;

		[DataMember]
		public string Icon;

		[DataMember]
		public string AvatarDecorationSprite;

		[DataMember]
		public string LoadingTitleKey;

		[DataMember]
		public string LoadingColorSchema;

		[DataMember]
		public string[] TravelingToKeys;

		[DataMember]
		public string[] ReturningToKeys;

		[DataMember]
		public string[] LoadingTips;

		[DataMember]
		public InfoPopupItemData[] InfoPopupItems;

		[DataMember]
		public string TapToPlayTipKey;

		[DataMember]
		public string ObjectiveBannerKey;

		[DataMember]
		public RunHint CustomHint;

		[DataMember]
		public string PopupTextKey;

		[DataMember]
		public string EventWidgetSprite;

		[DataMember]
		public string LoadingScreenSprite;

		[DataMember]
		public string StagesImage;

		[DataMember]
		public string SelectionScreenSprite;
	}
}
