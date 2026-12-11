using SYBO.Subway.Meta.Data;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class RewardDropdown : Dropdown
	{
		[SerializeField]
		private RewardItemWidget _rewardItem;

		[SerializeField]
		private bool _showReward;

		[SerializeField]
		private TMP_Text _message;

		public void Initialize(RewardItemData data, string message = null)
		{
		}
	}
}
