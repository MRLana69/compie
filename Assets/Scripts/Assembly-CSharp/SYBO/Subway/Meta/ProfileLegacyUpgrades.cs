using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class ProfileLegacyUpgrades
	{
		[DataMember]
		public bool DoubleCoinsActive;

		[DataMember]
		public Dictionary<string, int> PowerupLevels;
	}
}
