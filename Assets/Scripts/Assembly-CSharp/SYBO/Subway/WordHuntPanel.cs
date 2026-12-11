using UnityEngine;

namespace SYBO.Subway
{
	public class WordHuntPanel : TabbedPanel
	{
		[SerializeField]
		private WordHuntStateWidget _wordHuntStateWidget;

		[SerializeField]
		private WordHuntDayRewardWidget[] _rewardWidgets;

		protected override void OnEnable()
		{
		}

		public void ClearInGameNotifications()
		{
		}
	}
}
