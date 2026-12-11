using UnityEngine;

namespace UI
{
	public class DailyChallengeColorChanger : MonoBehaviour
	{
		public UILabel shadowLabel;

		public Color MyColorActive;

		public Color MyColorInactive;

		public Color shadowColorActive;

		public Color shadowColorInactive;

		private string _letterColorActiveAsString;

		private string _letterColorInactiveAsString;

		private string _shadowColorActiveAsString;

		private string _shadowColorInactiveAsString;

		private UILabel _myLabel;

		private string _cachedText;

		private string _cachedDailyWord;

		private IntMask _cachedDailyMask;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void Update()
		{
		}

		private void EncodeColors()
		{
		}

		private void UpdateDailyWord()
		{
		}
	}
}
