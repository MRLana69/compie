using System;
using System.Runtime.Serialization;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class InterstitialsGlobalCapData
	{
		[DataMember]
		[Required]
		public int SessionCap;

		[Required]
		[DataMember]
		public int DailyCap;

		[Required]
		[DataMember]
		public int MinInterval;

		[DataMember]
		public RequirementsCollection Requirements;
	}
}
