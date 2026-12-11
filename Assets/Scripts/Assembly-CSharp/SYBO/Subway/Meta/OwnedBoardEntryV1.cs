using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class OwnedBoardEntryV1
	{
		[DataMember]
		public string ID;

		[DataMember]
		public Dictionary<string, bool> OwnedUpgrades;
	}
}
