using SYBO.Subway.Meta;
using UnityEngine;

namespace SYBO.Subway
{
	public class NotificationHighlightButton : ConditionalHighlightButton
	{
		[Space]
		[SerializeField]
		private BreadcrumbNotificationNode _notificationNode;

		[SerializeField]
		private BreadcrumbNotificationNodeMultiplePaths _notificationNodeMultiPath;

		[SerializeField]
		private bool _includeSeen;

		private InGameNotificationsManager _inGameNotificationsManager;

		protected override void Awake()
		{
		}

		protected void OnDestroy()
		{
		}

		protected override bool IsHighlightCondition()
		{
			return false;
		}
	}
}
