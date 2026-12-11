using System;
using System.Runtime.Serialization;
using SYBO.Subway.App;

namespace SYBO.Subway.Services
{
	[Serializable]
	public class GetProfileResponse : RestResponse
	{
		[DataMember]
		public DateTime Updated;

		[DataMember]
		public string Hash;

		[DataMember]
		public string Profile;

		[DataMember]
		public int Version;
	}
}
