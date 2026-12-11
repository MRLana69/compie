using System;

namespace UI.Screens
{
	public class LeaderboardScreenManager
	{
		public enum LeaderboardScreenState
		{
			Offline = 0,
			Facebook = 1,
			GameCenter = 2,
			FacebookAndGamecenter = 3,
			AgeRestricted = 4
		}

		private static LeaderboardScreenManager _instance;

		public Action<LeaderboardScreenState> OnLeaderboardScreenStateChangedEvent;

		private LeaderboardScreenState _screenState;

		public LeaderboardScreenState screenState
		{
			get
			{
				return LeaderboardScreenState.Offline;
			}
			private set
			{
			}
		}

		public static LeaderboardScreenManager Instance => null;

		public static bool isInitialized => false;

		private void ScreenStateChanged(LeaderboardScreenState newState)
		{
		}

		private void UpdateScreenState()
		{
		}
	}
}
