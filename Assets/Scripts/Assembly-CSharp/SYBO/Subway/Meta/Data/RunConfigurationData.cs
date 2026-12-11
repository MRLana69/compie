using System.Collections.Generic;
using System.Runtime.Serialization;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[ValidatableData]
	public class RunConfigurationData
	{
		private const string PointsKey = "Points";

		[Required]
		[DataMember]
		public ReviveCostsData ReviveCosts;

		public Dictionary<string, Dictionary<string, float>> ConversationRate;

		[DataMember]
		public ReviveWithSingleBonusData ReviveWithSingleBonusData;

		[DataMember]
		public ReviveWithMultipleBonusData ReviveWithMultipleBonusData;

		public float GetConvertionRateToPoints(CurrencyType currency)
		{
			return 0f;
		}
	}
}
