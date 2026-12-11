using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class LegacyAuthStoredData
	{
		[DataMember]
		public LegacyAuthUser legacyAuthUser;

		[DataMember]
		public LegacyAuthRefreshToken legacyAuthRefreshToken;

		[DataMember]
		public LegacyAuthIdentityToken legacyAuthIdentityToken;

		[DataMember]
		public DateTime Expiration;
	}
}
