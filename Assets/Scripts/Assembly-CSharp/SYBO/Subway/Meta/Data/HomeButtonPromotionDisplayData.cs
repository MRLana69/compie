using System;
using System.Runtime.Serialization;
using SYBO.Common;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class HomeButtonPromotionDisplayData : BasePromotionDisplayData
	{
		[DataMember]
		[IgnoreIfDefault]
		public bool ShowTimer;

		public override DisplayInfoType DisplayInfoType => DisplayInfoType.None;
	}
}
