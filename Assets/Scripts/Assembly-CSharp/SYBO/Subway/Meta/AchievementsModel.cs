using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class AchievementsModel : ModelBase
	{
		public const string FilePath = "achievements.json";

		[DataMember]
		public List<AchievementState> Achievements;

		public override string Identifier => null;

		public override string FileName => null;

		public AchievementState GetByType(string type)
		{
			return null;
		}
	}
}
