using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class LegacyAuthIdentityToken
	{
		[DataMember]
		public string Data;

		[DataMember]
		public bool IsValid;

		[DataMember]
		public int TimeToLive;
	}
}
