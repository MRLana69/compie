using System.Runtime.Serialization;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[ValidatableData]
	public class MissionsData
	{
		[Required]
		public MissionSetData[] StorySets;

		[Required]
		public MissionSetData[] RepeatableSets;

		public int SkipPriceMin;

		public int SkipPriceMax;

		public int SkipInflation;

		[DataMember]
		public TargetIconMapping[] Icons;

		[DataMember]
		public int CompletedMissionsAdsHoursInterval;

		public string GetFallbackIcon()
		{
			return null;
		}

		public string GetIconId(MissionTarget target)
		{
			return null;
		}
	}
}
