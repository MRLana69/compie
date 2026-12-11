using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class InGameNotificationsModel : ModelBase
	{
		public const string FilePath = "ingame_notifications.json";

		[DataMember]
		public List<InGameNotificationInstance> CurrentNotifications;

		public override string Identifier => null;

		public override string FileName => null;

		public void RemoveExpired(DateTime currentTime)
		{
		}

		public void RemoveAll(Predicate<InGameNotificationInstance> predicate)
		{
		}

		public void AddNotification(InGameNotificationInstance notificationInstance)
		{
		}

		public void Remove(string id, UINotificationType type)
		{
		}

		public InGameNotificationInstance GetById(string id, UINotificationType type)
		{
			return null;
		}

		public void MarkAsSeen(InGameNotificationInstance instance)
		{
		}
	}
}
