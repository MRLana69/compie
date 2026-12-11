using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	public class ProfileLegacyMissions
	{
		[DataMember]
		public int CurrentMissionSet;

		[DataMember]
		public MissionEntry[] ActiveMissions;

		[DataMember]
		public bool IsCurrentSetCompletedOnceWithAds;

		[DataMember]
		public DateTime CurrentCompleteWithAdsMissionSetAt;

		[DataMember]
		public int CurrentSkipWithAdsMission;
	}
}
