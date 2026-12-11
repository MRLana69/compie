using System.Runtime.Serialization;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[ValidatableData]
	public class HuntData
	{
		[Required]
		[DataMember]
		public WordHuntData WordHunt;

		[Required]
		[DataMember]
		public CharacterHuntData CharacterHunt;

		[DataMember]
		public SeasonHuntConfigurationData SeasonHuntConfiguration;

		[DataMember]
		[Required]
		public SeasonHuntData[] SeasonHunts;
	}
}
