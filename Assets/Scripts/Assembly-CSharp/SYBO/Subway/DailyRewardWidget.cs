using System.Collections.Generic;
using SYBO.Components.UI;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;
using SYBO.Subway.Meta.Models.Calendar;
using SYBO.Subway.UI.Schemas;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class DailyRewardWidget : MonoBehaviour
	{
		private const string CalendarRewardClaimedKey = "ui.common.claimed";

		private const string CalendarRewardTooltipLockedKey = "ui.calendar.tooltip_reward_locked_date";

		private const string CalendarRewardTooltipLockedSpecialKey = "ui.calendar.tooltip_special_reward_locked";

		private const string CalendarDayKey = "ui.calendar.format_day";

		private const string CalendarClaimKey = "ui.common.claimUpperCase";

		[SerializeField]
		private SYBOButton _button;

		[SerializeField]
		private Transform _tooltipAnchor;

		[SerializeField]
		private Transform _leftTooltipAnchor;

		[SerializeField]
		private Transform _rightTooltipAnchor;

		[SerializeField]
		private GameObject _staticLoaderRoot;

		[SerializeField]
		private GameObject _specialLockedLoader;

		[SerializeField]
		private GameObject _lockedLoader;

		[SerializeField]
		private GameObject _multipleUnclaimedLoader;

		[SerializeField]
		private GameObject _multipleClaimedLoader;

		[SerializeField]
		private ModularRewardWidget _rewardWidget;

		[SerializeField]
		private Transform _itemRoot;

		[SerializeField]
		private TMP_Text _bottomDayText;

		[SerializeField]
		private TMP_Text _bottomClaimedDayText;

		[SerializeField]
		private GameObject _defaultGroupRoot;

		[SerializeField]
		private GameObject _claimedGroupRoot;

		[SerializeField]
		private GameObject _lockedGroupRoot;

		[SerializeField]
		private GameObject _starsFx;

		[SerializeField]
		private ParticleSystem _particleSystem;

		[Space]
		[SerializeField]
		private SkinnedRewardWidgetColorReceiver _colorSchemaReceiver;

		private CalendarRewardStateData _stateData;

		private Camera _renderCamera;

		private CalendarInstanceData _calendarInstance;

		private List<RewardItemData> _validRewards;

		private CalendarManager _calendarManager;

		private CalendarWidgetColorSchema _colorSchema;

		private bool _leftmost;

		private bool _rightmost;

		private int _tooltipInstanceId;

		private void Awake()
		{
		}

		private void ResetFXs()
		{
		}

		private void TryPlayFXs()
		{
		}

		public void SetRenderElements(Camera renderCamera)
		{
		}

		public void SetData(CalendarRewardStateData stateData, CalendarInstanceData calendarInstance, UIColorSchema colorSchema, bool leftmost, bool rightmost)
		{
		}

		public void Refresh()
		{
		}

		private void UpdateWidgetSkin()
		{
		}

		private void TryApplyColorSchema()
		{
		}

		private void UpdateRewardImage()
		{
		}

		private void UpdateText()
		{
		}

		private string GetLocalizedDay()
		{
			return null;
		}

		private void ShowTooltip()
		{
		}

		public void HideTooltips()
		{
		}

		private string GetTooltipText()
		{
			return null;
		}

		private void HandleButtonClick()
		{
		}

		private void OpenLateClaimPopup()
		{
		}

		private void OnDestroy()
		{
		}

		public void Dismiss()
		{
		}
	}
}
