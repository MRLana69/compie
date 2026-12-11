using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class ProfileLegacyRevive
	{
		[DataMember]
		public int RunsWithoutReviving;

		[DataMember]
		public int NumberOfIgnoredReviveBonuses;
	}
}
