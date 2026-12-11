using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	public class ProfileLegacyAchievementState
	{
		[DataMember]
		public int Type;

		[DataMember]
		public int Progress;

		[DataMember]
		public int Tier;
	}
}
