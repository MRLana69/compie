using SYBO.Subway.Meta.Data;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class WordHuntDayRewardWidget : MonoBehaviour
	{
		private const string DayKey = "ui.time.day";

		private const string MaxStreakSuffix = "+";

		[SerializeField]
		private TextMeshProUGUI _dayStreakText;

		[SerializeField]
		private RewardItemWidget _rewardWidget;

		[SerializeField]
		private bool _use3DModel;

		[SerializeField]
		private GameObject[] _currentDayElements;

		[SerializeField]
		private GameObject[] _collectedElements;

		public void SetData(RewardItemData rewardItemData, int streakTarget, bool isMaxStreak)
		{
		}

		public void SetRewardStatus(bool isCurrentReward, bool wasCollected)
		{
		}
	}
}
