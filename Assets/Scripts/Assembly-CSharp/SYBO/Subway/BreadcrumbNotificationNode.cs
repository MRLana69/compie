using System.Collections.Generic;
using SYBO.Subway.Meta;
using UnityEngine;

namespace SYBO.Subway
{
	public class BreadcrumbNotificationNode : MonoBehaviour
	{
		[SerializeField]
		private FTUEPopupItem[] _ftuePopupItems;

		[Space]
		[SerializeField]
		private NotificationIndicatorWidget _indicator;

		[SerializeField]
		private string _nodePath;

		[SerializeField]
		private UINotificationType _forceType;

		[SerializeField]
		private UINotificationType[] _priorityOrder;

		[SerializeField]
		private bool _includeSeen;

		[SerializeField]
		private bool _checkOnStart;

		[SerializeField]
		private bool _applyPriority;

		private List<InGameNotificationInstance> _nodeNotifications;

		public InGameNotificationInstance DisplayedNotificationInstance { get; private set; }

		public string NodePath => null;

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

		public void SetPath(string path)
		{
		}

		public bool CheckForNotifications()
		{
			return false;
		}

		public void ClearNotification()
		{
		}

		public void SyncToNode(BreadcrumbNotificationNode node)
		{
		}

		private void ShowNotificationBadge(int count = 1)
		{
		}

		private void ApplyPriority(List<InGameNotificationInstance> notifs)
		{
		}
	}
}
