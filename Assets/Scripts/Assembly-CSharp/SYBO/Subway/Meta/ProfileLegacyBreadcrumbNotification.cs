using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class ProfileLegacyBreadcrumbNotification
	{
		[DataMember]
		public string Path;

		[DataMember]
		public UINotificationType Type;

		[DataMember]
		public DateTime CreationTime;

		[DataMember]
		public DateTime Expiration;

		[DataMember]
		public string SeenPath;

		[DataMember]
		public bool CanBeSeen;
	}
}
