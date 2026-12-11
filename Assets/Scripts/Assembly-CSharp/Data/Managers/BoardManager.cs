using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using Info;

namespace Data.Managers
{
	public static class BoardManager
	{
		public enum ScreenContext
		{
			BoardScreen = 0,
			LimitedBoardPopup = 1,
			BoardPromotionPopup = 2
		}

		private static readonly CultureInfo ONLINESETTINGS_DATETIME_CULTUREINFO;

		private static bool[] _displayCustomSets;

		public const int MAX_THEMES_PER_BOARD = 2;

		[CompilerGenerated]
		private static Action m_boardSelected;

		[CompilerGenerated]
		private static Action<Hoverboard.BoardAbility> m_themeActiveStateChanged;

		[CompilerGenerated]
		private static Action<Boards.BoardId> m_boardUnlocked;

		public static event Action boardSelected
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

		public static event Action<Hoverboard.BoardAbility> themeActiveStateChanged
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

		public static event Action<Boards.BoardId> boardUnlocked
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

		static BoardManager()
		{
		}

		public static Boards.BoardId GetCurrentlyShownBoard(ScreenContext context)
		{
			return Boards.BoardId.normal;
		}

		public static int GetCurrentlyShownHoverboardTheme(ScreenContext context)
		{
			return 0;
		}

		public static void SelectCurrentlyShownBoard(ScreenContext context)
		{
		}

		public static void ChangeThemeActiveState(ScreenContext context, Hoverboard.BoardAbility boardAbility = Hoverboard.BoardAbility.None)
		{
		}

		public static void ResetDisplayedCustomSets(Boards.BoardId newBoard)
		{
		}

		private static bool IsThemeActiveForUIIndex(Boards.BoardId board, int uiIndex)
		{
			return false;
		}

		public static bool IsCustomSetEquippedForBoard(Boards.BoardId boardId, int themeIndex)
		{
			return false;
		}

		public static bool ShouldCustomSetBeDisplayed(int themeIndex)
		{
			return false;
		}

		public static void DisplayCustomSet(int themeIndex, bool display)
		{
		}

		public static Boards.BoardId? GetEventBoardType()
		{
			return null;
		}

		public static bool IsBoardTrySpecialPowerBoard(Boards.BoardId boardId)
		{
			return false;
		}

		public static bool IsBoardEventLimitedExpiredBoard(Boards.BoardId boardId)
		{
			return false;
		}

		public static bool HasBoardBeenSeen(Boards.BoardId boardId)
		{
			return false;
		}

		public static void MarkHoverboardAsSeen(Boards.BoardId boardId)
		{
		}

		public static void UnlockBoard(Boards.BoardId boardId)
		{
		}

		public static void LockBoard(Boards.BoardId boardId)
		{
		}

		public static int CountBoardThemesUnlocked()
		{
			return 0;
		}

		public static bool IsBoardOwned(Boards.BoardId boardId)
		{
			return false;
		}

		public static bool IsThemeOwned(Boards.BoardId boardId, HoverboardThemes.ThemeIdentifier themeId)
		{
			return false;
		}

		public static bool IsThemeActive(Boards.BoardId boardId, HoverboardThemes.ThemeIdentifier themeId)
		{
			return false;
		}

		public static bool IsBoardAbilityActive(Boards.BoardId boardId, Hoverboard.BoardAbility ability)
		{
			return false;
		}

		public static bool HasThemeBeenSeen(Boards.BoardId boardId, HoverboardThemes.ThemeIdentifier themeId)
		{
			return false;
		}

		public static bool HasAllThemesBeenSeen(Boards.BoardId boardId)
		{
			return false;
		}

		public static void SetThemeAcquired(Boards.BoardId boardId, HoverboardThemes.ThemeIdentifier themeId)
		{
		}

		public static void SetThemeActive(Boards.BoardId boardId, HoverboardThemes.ThemeIdentifier themeId, bool active)
		{
		}

		public static void SetThemeSeen(Boards.BoardId boardId, HoverboardThemes.ThemeIdentifier themeId)
		{
		}

		public static bool DoesBoardHaveThemes(Boards.BoardId boardId)
		{
			return false;
		}

		public static bool AreAllNewThemesSeenForBoard(Boards.BoardId boardId)
		{
			return false;
		}

		private static DateTime DefaultExpirationDateForHoverboard(Boards.BoardId bId)
		{
			return default;
		}

		public static DateTime BoardExpirationDate(Boards.BoardId boardId)
		{
			return default;
		}

		public static DateTime BoardStartAvailabilityDate(Boards.BoardId boardId)
		{
			return default;
		}

		public static bool IsBoardActive(Boards.BoardId boardId)
		{
			return false;
		}

		public static bool IsBoardDisabled(Boards.BoardId boardId)
		{
			return false;
		}

		public static TimeSpan BoardExpirationTimespan(Boards.BoardId boardId)
		{
			return default;
		}
	}
}
