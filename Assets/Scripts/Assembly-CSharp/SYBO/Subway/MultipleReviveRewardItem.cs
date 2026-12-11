using SYBO.Components.UI;
using SYBO.Subway.Meta.Data;
using SYBO.Subway.UI;
using UnityEngine;

namespace SYBO.Subway
{
	public class MultipleReviveRewardItem : MonoBehaviour
	{
		[SerializeField]
		private GameObject _spinGlow;

		[SerializeField]
		private ModularRewardWidget _rewardWidget;

		[SerializeField]
		private GameObject _arrow;

		[SerializeField]
		private GameObject _claimedOverlay;

		[SerializeField]
		private GameObject _nextUnderlay;

		[SerializeField]
		private GameObject _nextOverlay;

		[SerializeField]
		private SYBOButton _tooltipButton;

		[SerializeField]
		private TooltipArrowAnchor _tooltipAnchorArrow;

		[SerializeField]
		private Transform _tooltipAnchorPoint;

		[SerializeField]
		private Transform _tooltipContainer;

		private ReviveRewardState _state;

		private bool _hasNext;

		private RewardItemData _reward;

		public void Initialize(RewardItemData reward, int index, int totalRewards)
		{
		}

		private void OnShowTooltip()
		{
		}

		public void TryShow()
		{
		}

		public void ProgressState()
		{
		}

		private void UpdateVisuals()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
