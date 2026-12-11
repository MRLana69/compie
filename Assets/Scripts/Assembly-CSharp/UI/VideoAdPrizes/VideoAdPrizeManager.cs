using System;
using System.Collections.Generic;
using UI.Screens.RewardManagement;

namespace UI.VideoAdPrizes
{
	public class VideoAdPrizeManager
	{
		public const string LOGGING_SYMBOL = "ENABLE_VIDEO_AD_PRIZE_MANAGER_LOGS";

		private const string ONLINE_SETTING_KEYS_REWARDED_FOR_VIDEO = "keys_rewarded_for_video_ad";

		public const int DEFAULT_NUMBER_OF_KEYS_TO_REWARD_FOR_VIDEO_AD = 3;

		private List<VideoAdPrize> _introPrizePool;

		private List<VideoAdPrize> _randomPrizePool;

		private VideoAdPrize _currentVideoAdPrize;

		private VideoAdPrizePools _videoAdPrizePools;

		private int _currentVideoAdPrizeIndex;

		private PrizePoolState _prizePoolState;

		private static VideoAdPrizeManager _instance;

		public PrizePoolState prizePoolState => PrizePoolState.Intro;

		public static VideoAdPrizeManager instance => null;

		private VideoAdPrizeManager()
		{
		}

		public void DebugReload()
		{
		}

		private void SetVideoAdPrizeIndexes()
		{
		}

		private void InitPrizePools()
		{
		}

		private void InitRandomPrizePool()
		{
		}

		public void GiveReward(UnlockItemSource rewardSource)
		{
		}

		public void GoToNextVideoAdPrize()
		{
		}

		private void ResetRandomPrizePoolIfAllPrizesTaken()
		{
		}

		private void ResetRandomPrizePool()
		{
		}

		public bool IsVideoForKeysAvailable()
		{
			return false;
		}

		private bool AbleToWatchAVideoForKeysToday()
		{
			return false;
		}

		public DateTime GetLastTimeAVideoForKeysWasSeen()
		{
			return default;
		}

		public int GetAmountOfKeysRewardedForVideo()
		{
			return 0;
		}

		public VideoAdPrize GetVideoAdPrize()
		{
			return null;
		}

		private void UpdatePrizePoolState()
		{
		}

		private bool HasVideoAdPrizeIndexChanged()
		{
			return false;
		}

		private void UpdateValueOfCurrentVideoAdPrizeIndex()
		{
		}

		private int GetRandomVideoAdPrizeSeed()
		{
			return 0;
		}

		private void SetNewVideoAdPrize()
		{
		}

		private void SetIntroPrize()
		{
		}

		private VideoAdPrize GetIntroPoolPrize()
		{
			return null;
		}

		private void SetRandomPrize()
		{
		}

		public static void Log(object message)
		{
		}
	}
}
