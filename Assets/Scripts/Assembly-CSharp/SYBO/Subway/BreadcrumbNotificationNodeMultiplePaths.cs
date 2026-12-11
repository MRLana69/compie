using System.Collections.Generic;
using SYBO.Subway.Meta;
using UnityEngine;

namespace SYBO.Subway
{
	public class BreadcrumbNotificationNodeMultiplePaths : MonoBehaviour
	{
		[SerializeField]
		private FTUEPopupItem[] _ftuePopupItems;

		[Space]
		[SerializeField]
		private NotificationIndicatorWidget _indicator;

		[SerializeField]
		private List<NotificationPathSet> _nodePaths;

		[SerializeField]
		private UINotificationType _forceType;

		[SerializeField]
		private bool _checkOnStart;

		public InGameNotificationInstance DisplayedNotificationInstance { get; set; }

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void Start()
		{
		}

		private void HandleNotificationsChange()
		{
		}

		public bool CheckForNotifications()
		{
			return false;
		}

		private List<InGameNotificationInstance> GetNotifications(NotificationPathSet nodePath)
		{
			return null;
		}

		private void ShowNotificationBadge(int count = 1)
		{
		}
	}
}
