using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class UpgradesModelV1 : ModelBase
	{
		[DataMember]
		public bool DoubleCoinsActive;

		[DataMember]
		public Dictionary<string, int> PowerupLevels;

		public override string Identifier => null;

		public override string FileName => null;
	}
}
