using System;
using System.Runtime.Serialization;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data.Challenge
{
	[Serializable]
	public class ChallengeSet
	{
		[Required]
		[DataMember]
		public string Id;

		[Required]
		[DataMember]
		public string TimeSlotId;

		[Required]
		[DataMember]
		public string[] ChallengesIds;

		private string _challengesIdsKey;

		[DataMember]
		public RequirementsCollection Participation;

		public TimeSlotData TimeSlot => null;

		public ChallengeSetEntry[] Challenges => null;

		public ChallengeSetEntry GetChallengeEntry(DateTime date, out DateTime startTime)
		{
			startTime = default;
			return null;
		}

		public DateTime GetEndDate()
		{
			return default;
		}
	}
}
