using System;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using UnityEngine;

namespace Kiloo.Common.Plugins.Notifications.Internal
{
	internal class NotificationsMessageHelper : MonoBehaviour
	{
		[CompilerGenerated]
		private Action<string> m_notificationReceived;

		[CompilerGenerated]
		private Action<string> m_registerForRemoteNotificationsCompleted;

		[CompilerGenerated]
		private Action<string> m_unregisterForRemoteNotificationsCompleted;

		public event Action<string> notificationReceived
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

		public event Action<string> registerForRemoteNotificationsCompleted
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

		public event Action<string> unregisterForRemoteNotificationsCompleted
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

		[UsedImplicitly]
		private void OnNotificationReceived(string payload)
		{
		}

		[UsedImplicitly]
		private void OnRegisterForRemoteNotificationsCompleted(string regid)
		{
		}

		[UsedImplicitly]
		private void OnUnregisterForRemoteNotificationsCompleted(string success)
		{
		}
	}
}
