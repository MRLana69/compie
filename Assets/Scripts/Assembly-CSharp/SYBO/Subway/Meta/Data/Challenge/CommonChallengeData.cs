using System;
using System.Runtime.Serialization;
using SYBO.Common;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data.Challenge
{
	[Serializable]
	public class CommonChallengeData
	{
		[Required]
		[DataMember]
		public DefaultChallengeHintData DefaultHints;

		[IgnoreIfDefault]
		[DataMember]
		public Currency DefaultSkipStageValue;

		[DataMember]
		[IgnoreIfDefault]
		public int MinHoursBetweenChallengesPopups;

		[DataMember]
		public CurrencyConversionData SkipCooldownConfiguration;

		[DataMember]
		public CurrencyConversionData SkipStageConfiguration;

		[DataMember]
		public Currency SkipStageCurrency;
	}
}
