using SYBO.Subway.Meta.Data;
using UnityEngine;
using UnityEngine.Events;

namespace SYBO.Subway
{
	public class RewardSlice : BaseRewardSlice
	{
		[SerializeField]
		protected Transform _rewardRoot;

		[SerializeField]
		private IntValueWidget _currentCoinsText;

		[SerializeField]
		private IntValueWidget _currentKeysText;

		[SerializeField]
		private EventCoinsMiniBar _eventCoinsMiniBar;

		[SerializeField]
		private MenuHoverboardContainer _hoverboardContainerPrefab;

		[SerializeField]
		private RewardDetailsWidget _rewardDetails;

		[SerializeField]
		private UnityEvent _onRewardDisplayed;

		protected GameObject _rewardInstance;

		protected UIItemVisualsSystem _itemVisualsSystem;

		protected override void Awake()
		{
		}

		public override void PrepareShow()
		{
		}

		protected virtual void PrepareForShowingReward()
		{
		}

		protected override void SetData(RewardSliceStateInfo stateInfo)
		{
		}

		protected GameObject CreateRewardModel(RewardItemData reward)
		{
			return null;
		}

		protected virtual void OnRewardDisplayed()
		{
		}

		protected void DisplayRewardDetails(RewardItemData reward)
		{
		}

		protected virtual void CloseRewardDetails()
		{
		}

		private GameObject GetRewardModel(RewardItemData rewardItemData)
		{
			return null;
		}

		protected virtual void ConfigureReward(GameObject rewardInstance, RewardItemData reward)
		{
		}
	}
}
