using UnityEngine;

namespace SYBO.Subway
{
	public class TabbedPanel : MonoBehaviour
	{
		[SerializeField]
		protected BreadcrumbNotificationNode _ingameNotificationNode;

		[SerializeField]
		private bool _alwaysClearNotifications;

		public string AnalyticsName;

		private bool _isVisited;

		protected virtual void OnEnable()
		{
		}

		protected virtual void OnDisable()
		{
		}

		protected virtual void SetNotification(BreadcrumbNotificationNode ingameNotificationNode)
		{
		}

		public void ClearNotification()
		{
		}

		public virtual void UpdatePanel()
		{
		}

		public virtual void RefreshPanel()
		{
		}

		public virtual void UpdateContent()
		{
		}

		public virtual void ViewFullyShown()
		{
		}
	}
}
