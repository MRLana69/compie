using Info;

public class BoardScreenManager
{
	private static BoardScreenManager _instance;

	private bool _cameBackFromBundle;

	public static BoardScreenManager Instance => null;

	public Boards.BoardId forceSpecificBoard { get; set; }

	public bool forceRefreshOnBoardScreen { get; set; }

	public bool cameBackFromBundle
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool forceCenterOnSpecificBoard { get; set; }

	public bool willResetBoardAnimation { get; set; }

	public bool shouldResetThemeSelection { get; set; }

	public bool refreshBoardsWhenNotShowingPopup { get; set; }

	public Boards.BoardId currentlyShownBoardId { get; set; }

	public int currentlyShownThemeIndex { get; set; }

	private BoardScreenManager()
	{
	}

	public void ChangedDisplayedHoverboard(Boards.BoardId newBoard)
	{
	}
}
