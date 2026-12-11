using System;
using System.Runtime.Serialization;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway
{
	[Serializable]
	public class InfoPopupItemData
	{
		[DataMember]
		public string TitleKey;

		[Required]
		[DataMember]
		public string TextKey;

		[DataMember]
		public string Icon;
	}
}
