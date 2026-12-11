using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class MissionsModel : ModelBase
	{
		public const string FilePath = "missions.json";

		[DataMember]
		public int CurrentMissionSet;

		[DataMember]
		public List<MissionEntry> ActiveMissions;

		[DataMember]
		public DateTime MissionSetLastAdsCheckUpdateTime;

		[DataMember]
		public int CurrentSkipWithAdsMission;

		[DataMember]
		public bool HasVisitedMissionsScreen;

		[DataMember]
		public int ScoreMultiplierLastVisit;

		public override string Identifier => null;

		public override string FileName => null;

		public void CompleteSet()
		{
		}

		public void MarkAsAvailableForAds()
		{
		}

		public bool IsActiveSetCompleted()
		{
			return false;
		}

		public bool IsActiveSetClaimable()
		{
			return false;
		}

		public bool IsActiveSetCompletedAndClaimed()
		{
			return false;
		}

		public void SetHasVisitedMissionsScreen(bool value)
		{
		}
	}
}
