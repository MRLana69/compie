using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public abstract class BaseSeasonHuntTokenRewardContainer : ModularRewardContainer3D
	{
		[SerializeField]
		private SeasonHuntTokenLoader _tokenModelLoader;

		[SerializeField]
		private SeasonHuntTokenImageLoader _tokenImageLoader;

		private SeasonHunt _currentSeasonHunt;

		public override void SetData(RewardItemData rewardItemData)
		{
		}
	}
}
