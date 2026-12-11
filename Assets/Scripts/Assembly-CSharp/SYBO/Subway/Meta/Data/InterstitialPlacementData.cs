using System;
using System.Runtime.Serialization;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class InterstitialPlacementData : BaseAdPlacementData
	{
		[Required]
		[DataMember]
		public RequirementsCollection InterstitialRequirements;
	}
}
