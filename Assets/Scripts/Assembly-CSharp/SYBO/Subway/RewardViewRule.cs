using System;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	[Serializable]
	public class RewardViewRule : IRewardViewProvider
	{
		[SerializeField]
		private RewardType _rewardType;

		[SerializeField]
		private RewardPlacement _placement;

		[SerializeField]
		private ViewConfigId _viewConfig;

		public ViewConfigId View => default;

		public bool ShouldUseView(RewardType rewardType, RewardPlacement placement)
		{
			return false;
		}
	}
}
