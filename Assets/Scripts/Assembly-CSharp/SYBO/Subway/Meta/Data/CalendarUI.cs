using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class CalendarUI
	{
		[DataMember]
		public string AccesPointIcon;

		[DataMember]
		public string HeaderImage;

		[DataMember]
		public string HeaderTitleKey;

		[DataMember]
		public string SubtitleKey;

		[DataMember]
		public string MegaRewardKey;

		[DataMember]
		public string DailyGiftTitleKey;

		[DataMember]
		public string ColorSchemaId;
	}
}
