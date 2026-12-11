using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class CityRewardContainer : ModularRewardContainer
	{
		[SerializeField]
		protected ImageLoader _iconLoader;

		private string _cityId;

		public override void SetData(RewardItemData rewardItemData)
		{
		}

		private string GetCityNameInternal()
		{
			return null;
		}
	}
}
