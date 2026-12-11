using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class ReviveData
	{
		[DataMember]
		public float ReviveTimeoutOverride;

		[DataMember]
		public float ReviveDelayBeforeInputOverride;
	}
}
