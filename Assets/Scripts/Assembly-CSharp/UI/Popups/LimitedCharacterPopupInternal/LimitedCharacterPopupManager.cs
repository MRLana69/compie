using System;
using System.Collections;
using System.Runtime.CompilerServices;
using SYBO.Subway.Info;

namespace UI.Popups.LimitedCharacterPopupInternal
{
	public class LimitedCharacterPopupManager
	{
		private Characters.CharacterId _currentCharacter;

		private static LimitedCharacterPopupManager _instance;

		private bool _isInitialized;

		private IEnumerator _startTimerCoroutine;

		private IEnumerator _endTimerCoroutine;

		[CompilerGenerated]
		private static Action m_OnLimitedCharacterStartedHandler;

		[CompilerGenerated]
		private static Action m_OnLimitedCharacterExpiredHandler;

		public Characters.CharacterId currentCharacter
		{
			get
			{
				return Characters.CharacterId.slick;
			}
			set
			{
			}
		}

		public int currentThemeIndex { get; set; }

		public static LimitedCharacterPopupManager Instance => null;

		public static event Action OnLimitedCharacterStartedHandler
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

		public static event Action OnLimitedCharacterExpiredHandler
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

		private LimitedCharacterPopupManager()
		{
		}

		private void Initialize()
		{
		}

		public bool IsCharacterAvailable()
		{
			return false;
		}

		public bool ShouldButtonBeVisible()
		{
			return false;
		}

		public bool CurrentlyShownCharacterMatchesEventItem()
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
