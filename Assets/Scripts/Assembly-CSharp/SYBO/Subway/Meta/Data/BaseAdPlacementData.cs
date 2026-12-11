using System;
using System.Runtime.Serialization;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class BaseAdPlacementData
	{
		[Required]
		[DataMember]
		public string ID;

		[Required]
		[DataMember]
		public string AdPlacementID;

		[DataMember]
		public int DailyCap;

		[DataMember]
		public int SessionCap;
	}
}
