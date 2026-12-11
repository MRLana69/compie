using System;
using System.Collections;
using System.Runtime.CompilerServices;
using Info;

namespace UI.Popups.LimitedBoardPopupInternal
{
	public class LimitedBoardPopupManager
	{
		private const Boards.BoardId CURRENT_BOARD_TYPE = Boards.BoardId.mumbaiBoard01;

		private bool _overwrittenBoardForNextShowing;

		private Boards.BoardId _overwrittenBoard;

		private static LimitedBoardPopupManager _instance;

		private bool _isInitialized;

		private IEnumerator _startTimerCoroutine;

		private IEnumerator _endTimerCoroutine;

		[CompilerGenerated]
		private static Action m_OnLimitedBoardStartedHandler;

		[CompilerGenerated]
		private static Action m_OnLimitedBoardExpiredHandler;

		public Boards.BoardId currentBoardId => Boards.BoardId.normal;

		public int currentlyShownThemeIndex { get; set; }

		public static LimitedBoardPopupManager instance => null;

		public static event Action OnLimitedBoardStartedHandler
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

		public static event Action OnLimitedBoardExpiredHandler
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

		private LimitedBoardPopupManager()
		{
		}

		public void OverrideNextShowingWithBoard(Boards.BoardId board)
		{
		}

		private void Initialize()
		{
		}

		private void OnPopupClosed(string s)
		{
		}

		public bool IsBoardAvailable()
		{
			return false;
		}

		public bool ShouldButtonBeVisible()
		{
			return false;
		}

		private void StartTimer()
		{
		}

		private IEnumerator Timer(float timeLeft, Action handler)
		{
			return null;
		}
	}
}
