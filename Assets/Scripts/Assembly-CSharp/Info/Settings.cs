using System;
using System.Runtime.CompilerServices;

namespace Info
{
	public static class Settings
	{
		[CompilerGenerated]
		private static Action<bool> m_onTopRunChallengerSettingChanged;

		[CompilerGenerated]
		private static Action m_onSfxSettingChanged;

		[CompilerGenerated]
		private static Action m_onMusicSettingsChanged;

		public static bool optionSfx
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool optionMusic
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool optionTopRunChallengers
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool anySoundEnabled => false;

		public static bool optionReminder
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static event Action<bool> onTopRunChallengerSettingChanged
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public static event Action onSfxSettingChanged
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public static event Action onMusicSettingsChanged
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		static Settings()
		{
		}

		private static void HookUpEvents()
		{
		}

		private static void InitNotificationsIfNotInited()
		{
		}

		private static void OnApplicationPaused()
		{
		}

		private static void UpdateLocalNotificationsEnabledState()
		{
		}

		private static void RefreshSettings()
		{
		}

		private static void EnableReminderIfOSAllowsNotifications()
		{
		}

		public static void ToggleCurrentSfxOption()
		{
		}

		public static void ToggleCurrentMusicOption()
		{
		}

		public static void ToggleOptionReminders()
		{
		}

		public static void EnableAllSoundOptions()
		{
		}

		public static void DisableAllSoundOptions()
		{
		}
	}
}
