using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class SeasonHuntTokenRewardContainer : BaseSeasonHuntTokenRewardContainer
	{
		[SerializeField]
		private string _amountFormat;

		[SerializeField]
		private bool _isFormattedString;

		private string _tokenName;

		private int _tokensValue;

		private RewardItemData _rewardItemData;

		public override void SetData(RewardItemData rewardItemData)
		{
		}

		private void SetText(RewardItemData rewardItemData)
		{
		}

		protected virtual string OnSetTokensAmountTextInternal()
		{
			return null;
		}
	}
}
