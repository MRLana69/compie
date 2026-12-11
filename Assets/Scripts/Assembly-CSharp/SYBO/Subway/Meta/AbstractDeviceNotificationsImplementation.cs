using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using SYBO.Core.Logging;

namespace SYBO.Subway.Meta
{
	public abstract class AbstractDeviceNotificationsImplementation
	{
		[CompilerGenerated]
		private Action<DeviceNotification> m_NotificationReceived;

		protected Log _logger;

		public event Action<DeviceNotification> NotificationReceived
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		protected AbstractDeviceNotificationsImplementation(Log logger)
		{
		}

		public void Initialize()
		{
		}

		protected abstract void OnInitialize();

		public abstract Task<bool> RequestAuthorization();

		public abstract void SetupForSchedule();

		public abstract DeviceNotification Create();

		public abstract void Schedule(DeviceNotification notification);

		public abstract void Cancel(int notificationId);

		public abstract void Dismiss(int notificationId);

		public abstract void CancelAll();

		public abstract void DismissAll();

		public virtual void Update()
		{
		}

		public virtual void TriggerNext()
		{
		}

		protected void NotifyNotification(DeviceNotification notification)
		{
		}
	}
}
