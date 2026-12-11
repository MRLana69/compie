using System;
using System.Runtime.Serialization;

namespace SYBO.Subway
{
	[Serializable]
	public class InfoPopupData
	{
		[DataMember]
		public string TitleTextKey;

		[DataMember]
		public string SpeechBubbleTextKey;

		[DataMember]
		public string TitleImageId;

		[DataMember]
		public InfoPopupItemData[] Items;
	}
}
