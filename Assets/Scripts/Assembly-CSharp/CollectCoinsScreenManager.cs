using System;

public class CollectCoinsScreenManager
{
	public enum CollectCoinsScreenState
	{
		Offline = 0,
		Facebook = 1,
		GameCenter = 2,
		FacebookAndGamecenter = 3
	}

	private static CollectCoinsScreenManager _instance;

	public const int GCFriendsThreshold = 3;

	public Action<CollectCoinsScreenState> OnCollectCoinsScreenStateChangedEvent;

	private CollectCoinsScreenState _screenState;

	public CollectCoinsScreenState screenState
	{
		get
		{
			return CollectCoinsScreenState.Offline;
		}
		private set
		{
		}
	}

	public static CollectCoinsScreenManager Instance => null;

	public static bool isInitialized => false;

	private void ScreenStateChanged(CollectCoinsScreenState newState)
	{
	}

	private void UpdateScreenState()
	{
	}
}
