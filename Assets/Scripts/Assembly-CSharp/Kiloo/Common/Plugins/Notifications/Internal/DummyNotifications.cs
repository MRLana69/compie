using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Kiloo.Common.Plugins.Notifications.Internal
{
	public class DummyNotifications : INotifications, IEnumerable<INotification>, IEnumerable
	{
		private bool _enabledLocalNotificationLogs;

		[CompilerGenerated]
		private Action m_notificationReceived;

		public int count => 0;

		// C# has no syntax for parameterized property 'Item'.
		public INotification get_Item(int index)
		{
			return null;
		}

		public bool areNotificationsEnabled => false;

		public string registrationId => null;

		public string oldRegistrationId => null;

		public string errorMessage => null;

		public bool isErrorUserRecoverable => false;

		public event Action notificationReceived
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

		public void ClearNotifications()
		{
		}

		public void ScheduleLocalNotification(DateTime date, string title, string message, string soundName)
		{
		}

		public void ClearAllLocalNotifications()
		{
		}

		public void EnableLocalNotificationLogs()
		{
		}

		public Coroutine RegisterForRemoteNotifications(RegisterForRemoteNotificationsCompletedHandler onComplete = null)
		{
			return null;
		}

		public Coroutine UnregisterForRemoteNotifications(UnregisterForRemoteNotificationsCompletedHandler onComplete = null)
		{
			return null;
		}

		public void HandleUserRecoverableError()
		{
		}

		public IEnumerator<INotification> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		protected virtual void OnNotificationReceived()
		{
		}
	}
}
