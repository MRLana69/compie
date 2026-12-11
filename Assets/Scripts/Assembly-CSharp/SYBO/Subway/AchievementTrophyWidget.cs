using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class AchievementTrophyWidget : AchievementWidget
	{
		[SerializeField]
		private Sprite[] _lootBoxVisuals;

		[SerializeField]
		private Image[] _trophySlots;

		[SerializeField]
		private Image[] _trophyCheckmarks;

		[SerializeField]
		private Image _lootboxIcon;

		private UIItemVisualsSystem _itemVisualsSystem;

		protected override void UpdateInfo()
		{
		}

		private void SetupImage(int index, Sprite image, bool earned)
		{
		}
	}
}
