using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class ProfileLegacyBreadcrumbNotifications
	{
		[DataMember]
		public List<ProfileLegacyBreadcrumbNotification> CurrentNotifications;
	}
}
