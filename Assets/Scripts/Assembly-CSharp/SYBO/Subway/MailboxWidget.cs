using SYBO.Components.UI;
using UnityEngine;

namespace SYBO.Subway
{
	public class MailboxWidget : MonoBehaviour
	{
		[SerializeField]
		private NotificationIndicatorWidget _notification;

		[SerializeField]
		private ImageLoader _iconLoader;

		[SerializeField]
		private SYBOButton _button;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void UpdateState()
		{
		}
	}
}
