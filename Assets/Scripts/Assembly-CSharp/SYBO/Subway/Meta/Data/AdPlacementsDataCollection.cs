using System.Runtime.Serialization;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[ValidatableData]
	public class AdPlacementsDataCollection
	{
		[DataMember]
		public AdPlacementData[] AdPlacements;

		[DataMember]
		public DailyVideoPlacement DailyVideoPlacement;

		[Required]
		[DataMember]
		public InterstitialsData InterstitialsData;
	}
}
