using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class RewardImage : DynamicImage
	{
		[SerializeField]
		private RewardType _rewardType;

		protected override void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public void SetReward(RewardType type)
		{
		}

		private void HandleRewardVisualsRefreshed(RewardType type)
		{
		}

		private void OnVisualsRefreshed()
		{
		}

		private Sprite GetSprite()
		{
			return null;
		}

		public void Cleanup()
		{
		}
	}
}
