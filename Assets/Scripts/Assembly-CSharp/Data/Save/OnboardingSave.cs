using System;

namespace Data.Save
{
	public class OnboardingSave : DataManager<OnboardingSave>
	{
		public static bool allowSellHeadstartDuringRun
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool allowSellScoreboosterDuringRun
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool hasCollectedFromFriends
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool hasShownCollectPopup
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool hasShownFacebookPopup
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool hasShownHoverboardPopup
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool hasShownMissionIntroPopup
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool hasShownEndGameMissionPopup
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool isTutorialCompleted
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static int numberOfRunsSinceLastGuideline
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static int currentSessionCount
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static int currentHoverboardTutorialStep
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static int numberOfHoverboardsUsed
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static int firstNonTutorialRunSession
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static bool shouldShowCollectPopup
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool shouldShowFacebookPopup
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool shouldShowHoverboardPopup
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool shouldShowMissionIntroPopup
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool shouldShowEndGameMissionPopup
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static int lastShownTopRunIntroPopupVersionNumber
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static DateTime lastShownCloudSaveIntroduction
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public static bool ShouldShowStickersForCharacterThemes()
		{
			return false;
		}

		public static bool ShouldShowStickersForHoverboards()
		{
			return false;
		}
	}
}
