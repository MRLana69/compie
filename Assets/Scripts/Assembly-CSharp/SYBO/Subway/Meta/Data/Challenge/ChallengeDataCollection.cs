using System.Collections.Generic;
using System.Runtime.Serialization;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data.Challenge
{
	[ValidatableData]
	public class ChallengeDataCollection
	{
		[Required]
		[DataMember]
		public CommonChallengeData Common;

		[Required]
		public ChallengeUiCategory[] ChallengeUiCategories;

		[Required]
		public Dictionary<string, EliteChallenge> EliteChallenges;

		[Required]
		public ChallengeData[] Challenges;

		[DataMember]
		public ChallengeSetEntry[] ChallengeDefinitions;

		public void RegisterReferences()
		{
		}

		private ChallengeSetEntry[] GetChallengeDefinitions()
		{
			return null;
		}

		private Dictionary<string, EliteChallenge> GetEliteChallenges()
		{
			return null;
		}

		public ChallengeData GetById(string challengeId)
		{
			return null;
		}
	}
}
