using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	[DataContract]
	public class MailActor
	{
		[DataMember]
		public string UID;

		[DataMember]
		public string Name;
	}
}
