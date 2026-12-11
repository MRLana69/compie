using System;

namespace SYBO.Subway.Meta
{
	public abstract class DeviceNotification
	{
		public int Id;

		public string Channel;

		public DateTime DeliveryTime;

		public string Body;

		public string Title;

		public int BadgeNumber;

		public abstract void SetId(int value);

		public abstract void SetDeliveryTime(DateTime deliveryTime);

		public abstract void SetupTitle(string title);

		public abstract void SetBody(string body);

		public abstract void SetIcon(string icon);

		public abstract void SetBadge(int badge);
	}
}
