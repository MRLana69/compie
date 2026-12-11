using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Services
{
	[Serializable]
	public class StoreProfileRequest
	{
		[DataMember]
		public string Profile;

		[DataMember]
		public int Version;
	}
}
