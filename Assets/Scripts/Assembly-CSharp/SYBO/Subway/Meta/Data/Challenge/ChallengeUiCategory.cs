using System;
using System.Runtime.Serialization;
using SYBO.Components.Json;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data.Challenge
{
	[Serializable]
	public class ChallengeUiCategory
	{
		[Required]
		[EnumAsString]
		[DataMember]
		public ChallengeUiCategoryType Type;

		[DataMember]
		[Required]
		public string Label;

		[DataMember]
		public string SubLabel;

		[DataMember]
		public string EmptyLabel;

		[DataMember]
		public bool ShowEmpty;

		[DataMember]
		public bool RequiresActiveSeason;

		[Required]
		[DataMember]
		public string[] ChallengeIds;
	}
}
