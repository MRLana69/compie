using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class ProfileLegacyTrophyCase
	{
		[DataMember]
		public List<string> TrophiesEarned;
	}
}
