using SYBO.Subway.Meta.Data;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class SeasonTierRewardItemsWidget : MonoBehaviour
	{
		[SerializeField]
		private SeasonRewardItemWidget[] _rewardWidgets;

		[SerializeField]
		private Image _checkmark;

		public void SetData(RewardItemData[] rewardItemsData, bool claimed, bool showSpecialVisuals, Camera renderCamera, Transform modelRoot)
		{
		}

		private void SetIcon(bool claimed)
		{
		}

		private void SetRewards(RewardItemData[] rewardItemsData, bool showSpecialVisuals, Camera renderCamera, Transform modelRoot)
		{
		}

		public void Cleanup()
		{
		}
	}
}
