using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SYBO.Core.Logging;

namespace SYBO.Subway.Meta
{
	public class DeviceNotificationsManager
	{
		public List<DeviceNotification> EnqueuedNotifications;

		public List<DeviceNotification> IgnoredNotifications;

		public int IdIndex;

		private const int DisableForLaunches = 10;

		private const bool AutoBadge = true;

		private TimeSpan MinimumNotificationTime;

		private bool _onFocus;

		public bool HasAuthorization;

		private AbstractDeviceNotificationsImplementation _implementation;

		private NotificationsScheduler _scheduler;

		private Log _logger;

		private NotificationsInitializationState _state;

		public void Initialize()
		{
		}

		private void OnProfileLoaded(ProfileModel model)
		{
		}

		public NotificationsInitializationState GetState()
		{
			return NotificationsInitializationState.None;
		}

		public Task TryRequestAuthorization()
		{
			return null;
		}

		public Task RequestAuthorization()
		{
			return null;
		}

		public DateTime GetDeliveryTime(DateTime deliveryTime)
		{
			return default;
		}

		public DeviceNotification Create(string body, DateTime deliveryTime)
		{
			return null;
		}

		private DeviceNotification CreateInstance(string body, DateTime deliveryTime, List<DeviceNotification> queue)
		{
			return null;
		}

		private void OnApplicationFocus(bool focus)
		{
		}

		private void ClearDisplayedNotifications()
		{
		}

		private void CancelAndClear()
		{
		}

		private void RegisterNotifications()
		{
		}

		private void SetupNotifications(List<DeviceNotification> queue)
		{
		}

		public void Trigger(string body, DateTime deliveryTime)
		{
		}

		public void TriggerNext()
		{
		}

		public void Update()
		{
		}
	}
}
