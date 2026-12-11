using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class ProfileLegacyAchievements
	{
		[DataMember]
		public List<ProfileLegacyAchievementState> Achievements;

		[DataMember]
		public ProfileLegacyTrophyCase TrophyCase;
	}
}
