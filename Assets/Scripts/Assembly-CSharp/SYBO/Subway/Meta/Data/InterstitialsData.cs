using System;
using System.Runtime.Serialization;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class InterstitialsData
	{
		[DataMember]
		[Required]
		public InterstitialsGlobalCapData[] GlobalCaps;

		[DataMember]
		public InterstitialPlacementData[] InterstitialPlacements;
	}
}
