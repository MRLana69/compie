using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class AchievementState
	{
		[DataMember]
		public string Type;

		[DataMember]
		public int Progress;

		[DataMember]
		public int Tier;

		public void Merge(AchievementState otherEntry)
		{
		}
	}
}
