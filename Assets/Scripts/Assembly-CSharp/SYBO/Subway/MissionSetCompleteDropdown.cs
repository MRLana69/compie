using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class MissionSetCompleteDropdown : Dropdown
	{
		[SerializeField]
		private GameObject _storyReward;

		[SerializeField]
		private GameObject _repeatableReward;

		[SerializeField]
		private RewardItemWidget _rewardItemWidget;

		public void Initialize(RewardItemData reward)
		{
		}
	}
}
