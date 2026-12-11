using System;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public abstract class NonConsumableItemSkinButton : MonoBehaviour
	{
		[SerializeField]
		private Image _iconBackground;

		[SerializeField]
		private Image _iconForeground;

		[SerializeField]
		private Color _defaultIconColor;

		[SerializeField]
		private Image _selectedOutfitFrame;

		[SerializeField]
		private GameObject _lockedOutfitIndicator;

		[SerializeField]
		private BreadcrumbNotificationNode _notificationNode;

		private Action<NonConsumableItemSkinButton> _selectedCallback;

		public string SkinId { get; protected set; }

		public BreadcrumbNotificationNode NotificationNode => null;

		public void SetData(string skinId, Action<NonConsumableItemSkinButton> selectedCallback)
		{
		}

		public void SetLocked(bool isLocked)
		{
		}

		public void SetSelectionState(bool selected)
		{
		}

		public void InitializeNotification(string path)
		{
		}

		public void UpdateButtonNotifications(string itemId, bool isOwned)
		{
		}

		protected abstract string GetNotificationPath(string itemId, string skinId);

		protected void SetIcon(string backgroundColor, string foregroundColor, Sprite sprite = null)
		{
		}

		protected void SetBackgroundColor(string color)
		{
		}

		protected void SetBackgroundColor(Color color)
		{
		}

		protected void SetForegroundColor(string color)
		{
		}

		protected void SetForegroundColor(Color color)
		{
		}

		protected void SetIcon(Sprite sprite)
		{
		}

		protected Color ParseIconColor(string color)
		{
			return default;
		}

		public void OnButtonSelected()
		{
		}
	}
}
