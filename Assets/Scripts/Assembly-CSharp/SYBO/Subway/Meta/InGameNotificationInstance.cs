using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class InGameNotificationInstance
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

		public bool Seen => false;

		public bool IsExpired(DateTime now)
		{
			return false;
		}

		public bool IsPartiallySeen(string subPath)
		{
			return false;
		}

		public bool MarkPathSeen(string nodePath)
		{
			return false;
		}

		public void Unsee()
		{
		}

		public void Merge(InGameNotificationInstance otherNotificationInstance)
		{
		}
	}
}
