using System;
using Unity.Notifications.Android;

namespace SYBO.Subway.Meta
{
	public class GoogleDeviceNotification : DeviceNotification
	{
		public AndroidNotification AndroidNotification;

		public GoogleDeviceNotification(AndroidNotificationIntentData data)
		{
		}

		public GoogleDeviceNotification(string channel, string title, string icon)
		{
		}

		public GoogleDeviceNotification(string channel, string title)
		{
		}

		public override void SetupTitle(string title)
		{
		}

		public override void SetId(int value)
		{
		}

		public override void SetDeliveryTime(DateTime deliveryTime)
		{
		}

		public override void SetBody(string body)
		{
		}

		public override void SetIcon(string icon)
		{
		}

		public override void SetBadge(int badge)
		{
		}
	}
}
