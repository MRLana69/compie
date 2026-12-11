using UnityEngine;

namespace SYBO.Subway
{
	public class PowerupUpgradeLevelWidget : MonoBehaviour
	{
		[SerializeField]
		private GameObject _ownedLevelVisuals;

		[SerializeField]
		private GameObject _nextLevelVisuals;

		[SerializeField]
		private GameObject _maxLevelVisuals;

		[SerializeField]
		private string _durationFormat;

		public void ShowOwnedLevel()
		{
		}

		public void ShowNextLevel(int duration)
		{
		}

		public void ShowMaxLevelVisuals(int duration = -1)
		{
		}
	}
}
