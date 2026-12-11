using SYBO.Components.UI;
using SYBO.Subway.Meta.Data;
using SYBO.Subway.Meta.Models.Calendar;
using SYBO.Subway.UI.Schemas;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class MegaRewardWidget : MonoBehaviour
	{
		private const string MegaRewardTooltipLockedKey = "ui.calendar.mega_reward_locked";

		private const string MegaRewardTooltipOwnedKey = "ui.calendar.tooltip_mega_reward_claimed";

		private const string MegaRewardLockedKey = "ui.calendar.mega_reward_unclaimed";

		private const string MegaRewardCollectKey = "ui.seasonHunt.claimRewardAllCaps";

		private const string MegaRewardOwnedKey = "ui.calendar.mega_reward_claimed";

		[SerializeField]
		private SYBOButton _button;

		[SerializeField]
		private Transform _tooltipAnchor;

		[SerializeField]
		private Camera _renderCamera;

		[SerializeField]
		private ModularRewardWidget _rewardWidget;

		[SerializeField]
		private Transform _itemRoot;

		[SerializeField]
		private TMP_Text _claimedText;

		[SerializeField]
		private TMP_Text _notClaimedText;

		[SerializeField]
		private GameObject _defaultGroupRoot;

		[SerializeField]
		private GameObject _claimedGroupRoot;

		[SerializeField]
		private GameObject _counterBackground;

		[SerializeField]
		private TMP_Text _counterText;

		[SerializeField]
		private string _counterFormat;

		[SerializeField]
		private UIAnimation _animation;

		[SerializeField]
		private float _bounceAmount;

		[SerializeField]
		private float _bounceTime;

		[SerializeField]
		private SkinnedRewardWidgetColorReceiver _colorReceiver;

		[SerializeField]
		private GameObject _starsFx;

		[SerializeField]
		private ParticleSystem _particleSystem;

		private RewardItemData _reward;

		private CalendarRewardStatus _status;

		private CalendarInstanceData _instanceData;

		private CalendarWidgetColorSchema _colorSchema;

		private int _tooltipInstanceId;

		private bool ShouldShowTooltip => false;

		private void Awake()
		{
		}

		private void HandleRegularRewardClaimed()
		{
		}

		private void PlayNormalRewardClaimedAnimation()
		{
		}

		private void HandleAnimationCompleted()
		{
		}

		public void SetData(CalendarInstanceData instanceData, UIColorSchema colorSchema, bool init)
		{
		}

		private void Refresh(bool init = false)
		{
		}

		private void TryApplyColorSchema()
		{
		}

		private void LoadImage()
		{
		}

		private void UpdateCounter()
		{
		}

		private void HandleButtonClick()
		{
		}

		private void ShowTooltip()
		{
		}

		public void HideTooltips()
		{
		}

		private string GetButtonText()
		{
			return null;
		}

		private string GetTooltipText()
		{
			return null;
		}

		private void ResetFXs()
		{
		}

		private void TryPlayFXs()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
