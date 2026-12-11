using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class LegacyAuthRefreshToken
	{
		[DataMember]
		public string Data;
	}
}
