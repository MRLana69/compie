using System;
using System.Runtime.Serialization;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class DailyVideoPlacement : AdPlacementData
	{
		[DataMember]
		[Required]
		public int EndRunSessionCap;
	}
}
