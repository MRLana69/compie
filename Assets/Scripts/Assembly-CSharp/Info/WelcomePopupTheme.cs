using UnityEngine;

namespace Info
{
	public class WelcomePopupTheme : ScriptableObject
	{
		[SerializeField]
		private Color32[] _backupColors;

		private static WelcomePopupTheme _instance;

		public Color32[] colors;

		public Color32[] backupColors => null;

		public static WelcomePopupTheme instance => null;

		private WelcomePopupTheme()
		{
		}

		public void Reset()
		{
		}

		public void UpdateBackupColors()
		{
		}

		public void RefreshWelcomePopup()
		{
		}
	}
}
