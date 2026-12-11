using System.Threading.Tasks;
using SYBO.Core.Logging;
using Unity.Notifications.Android;

namespace SYBO.Subway.Meta
{
	public class GoogleDeviceNotificationsImplementation : AbstractDeviceNotificationsImplementation
	{
		private const string DefaultChannelId = "Default";

		private const string DefaultIcon = "icon_0";

		protected override void OnInitialize()
		{
		}

		public override Task<bool> RequestAuthorization()
		{
			return null;
		}

		public override void SetupForSchedule()
		{
		}

		public override DeviceNotification Create()
		{
			return null;
		}

		public override void Schedule(DeviceNotification notification)
		{
		}

		private void Schedule(GoogleDeviceNotification notification)
		{
		}

		private void OnNotificationReceived(AndroidNotificationIntentData notification)
		{
		}

		public override void Cancel(int notificationId)
		{
		}

		public override void Dismiss(int notificationId)
		{
		}

		public override void CancelAll()
		{
		}

		public override void DismissAll()
		{
		}

		public GoogleDeviceNotificationsImplementation(Log logger)
			: base(null)
		{
		}
	}
}
