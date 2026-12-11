using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SYBO.Subway.Info;

namespace Info
{
	public static class FacebookRewardsInfo
	{
		public enum FacebookRewardType
		{
			Coins = 0
		}

		public const int POPUP_DISPLAY_TIME_LIMIT = 300;

		public const int POPUP_DISPLAY_RUN_LIMIT = 6;

		public const string FACEBOOK_REWARD_RUN_LIMIT_KEY = "facebook_reward_run_limit";

		public const string FACEBOOK_REWARD_TIME_LIMIT_KEY = "facebook_reward_time_limit";

		public const Characters.CharacterId AWARDED_CHARACTER = Characters.CharacterId.facebookRewardCharacter01;

		public const int CHARACTER_THEME = 0;

		public static DateTime connectPopupLastShownOnGameOver;

		public static DateTime connectPopupLastShownOnFriendsScreen;

		public static Dictionary<FacebookRewardType, int> facebookRewardPack;

		[CompilerGenerated]
		private static Action<FacebookRewardType, int> m_OnFacebookRewardPaidOut;

		[CompilerGenerated]
		private static Action<Characters.CharacterId, int> m_OnFacebookCharacterReceived;

		public static event Action<FacebookRewardType, int> OnFacebookRewardPaidOut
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

		public static event Action<Characters.CharacterId, int> OnFacebookCharacterReceived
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

		public static bool CanPayoutReward()
		{
			return false;
		}

		public static bool ShouldShowConnectPopupOnGameOver(int showCounter)
		{
			return false;
		}

		public static bool ShouldShowConnectPopupOnFriendsScreen()
		{
			return false;
		}

		public static bool PayoutRewardIfPossible()
		{
			return false;
		}

		private static void PayoutReward()
		{
		}
	}
}
