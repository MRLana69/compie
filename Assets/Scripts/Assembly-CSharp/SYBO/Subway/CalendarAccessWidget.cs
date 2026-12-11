using SYBO.Components.UI;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Models.Calendar;
using UnityEngine;

namespace SYBO.Subway
{
	public class CalendarAccessWidget : MonoBehaviour
	{
		[SerializeField]
		private Transform _tooltipAnchor;

		[SerializeField]
		private BreadcrumbNotificationNodeMultiplePaths _notification;

		[SerializeField]
		private ImageLoader _iconLoader;

		[SerializeField]
		private Sprite _defaultIcon;

		[SerializeField]
		private GameObject _defaultBackground;

		[SerializeField]
		private GameObject _goldBackground;

		[SerializeField]
		private SYBOButton _button;

		private CalendarInstanceData _calendarInstance;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnProfileMerged(ProfileModel model)
		{
		}

		private void UpdateState()
		{
		}

		private void LoadIcon()
		{
		}

		private void HandleOpenPopup()
		{
		}
	}
}
