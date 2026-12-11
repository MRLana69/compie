using System;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class NotificationIndicatorWidget : MonoBehaviour
	{
		[Serializable]
		private class NotificationVisuals
		{
			public UINotificationType Type;

			public GameObject VisualRoot;

			public TextMeshProUGUI ParameterText;

			public string ParameterDefaultValue;
		}

		[SerializeField]
		private GameObject[] _commonElements;

		[SerializeField]
		private NotificationVisuals[] _visualTypes;

		[SerializeField]
		private bool _hideOnAwake;

		private void Awake()
		{
		}

		public void ShowNotification(UINotificationType notificationType, int notificationCount = 1)
		{
		}

		public void HideNotification()
		{
		}

		private void ShowNotificationVisuals(NotificationVisuals visuals, int notificationCount)
		{
		}
	}
}
