using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Kiloo.Common.Plugins.Notifications.Internal
{
	internal class AndroidNotifications : INotifications, IEnumerable<INotification>, IEnumerable, IDisposable
	{
		private List<AndroidNotification> _notifications;

		private RegisterForRemoteNotificationsCompletedHandler _onRegisterForRemoteNotificationsCompleted;

		private UnregisterForRemoteNotificationsCompletedHandler _onUnregisterForRemoteNotificationsCompleted;

		private NotificationsMessageHelper _messageHelper;

		private AndroidJavaObject _notificationsJavaObject;

		private AndroidJavaObject _localNotificationManager;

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

		private AndroidNotifications()
		{
		}

		public static INotifications Create(bool receiveNotifications)
		{
			return null;
		}

		private void Init(bool receiveNotifications)
		{
		}

		public void ClearNotifications()
		{
		}

		public void ScheduleLocalNotification(DateTime date, string title, string message, string soundName)
		{
		}

		private void LazyInitLocalNotifications()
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

		private IEnumerator RegisterForRemoteNotificationsCoroutine(RegisterForRemoteNotificationsCompletedHandler onComplete)
		{
			return null;
		}

		public Coroutine UnregisterForRemoteNotifications(UnregisterForRemoteNotificationsCompletedHandler onComplete = null)
		{
			return null;
		}

		private IEnumerator UnregisterForRemoteNotificationsCoroutine(UnregisterForRemoteNotificationsCompletedHandler onComplete)
		{
			return null;
		}

		public void HandleUserRecoverableError()
		{
		}

		public void Dispose()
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

		private void OnRegisterForRemoteNotificationsCompleted(string regid)
		{
		}

		private void OnUnregisterForRemoteNotificationsCompleted(string success)
		{
		}

		private void OnNotificationReceived(string payload)
		{
		}

		private static void Log(string msg)
		{
		}
	}
}
