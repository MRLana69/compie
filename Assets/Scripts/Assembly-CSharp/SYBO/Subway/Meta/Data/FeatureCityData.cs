using System;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class FeatureCityData
	{
		[Required]
		public string FeaturedCityID;

		[Required]
		public string TimeSlotId;

		public TimeSlotData TimeSlot => null;
	}
}
