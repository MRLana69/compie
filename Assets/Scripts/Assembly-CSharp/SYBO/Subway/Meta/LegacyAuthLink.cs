using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class LegacyAuthLink
	{
		[DataMember]
		public string id;

		[DataMember]
		public string type;
	}
}
