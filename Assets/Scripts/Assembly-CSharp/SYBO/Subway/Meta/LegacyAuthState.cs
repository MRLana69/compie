using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class LegacyAuthState
	{
		[DataMember]
		public LegacyAuthUser legacyAuthUser;

		[DataMember]
		public LegacyAuthRefreshToken legacyAuthRefresh;

		[DataMember]
		public LegacyAuthIdentityToken legacyAuthIdentity;
	}
}
