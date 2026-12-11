using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class LegacyAuthUser
	{
		[DataMember]
		public string id;

		[DataMember]
		public LegacyAuthLink[] links;
	}
}
