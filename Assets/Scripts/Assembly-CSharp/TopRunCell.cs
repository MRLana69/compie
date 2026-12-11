using System;
using TopRun;

public class TopRunCell
{
	public TopRunCellType cellType;

	public int rank;

	public int bestScore;

	public IPlayer player;

	public bool useDarkColour;

	public bool isLocalUser;

	public bool noPadding;

	public Action OnUpdateCell;

	public TopRunPlayerCell topRunPlayerCellScript;

	public void UpdateCell()
	{
	}
}
