using System.Runtime.Serialization;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	public class SeasonHuntConfigurationData
	{
		[DataMember]
		[Required]
		public Currency SkipPricePerToken;

		[Required]
		[DataMember]
		public CurrencyConversionData EventCoinsToCoins;

		[Required]
		[DataMember]
		public CurrencyConversionData KeysToEventCoins;
	}
}
