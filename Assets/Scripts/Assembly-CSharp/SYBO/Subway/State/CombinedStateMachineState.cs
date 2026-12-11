namespace SYBO.Subway.State
{
	public enum CombinedStateMachineState
	{
		Default = 0,
		Initialize = 1,
		MainMenu = 2,
		EnterRun = 3,
		Playing = 4,
		BeingMoved = 5,
		PauseCountdown = 6,
		Paused = 7,
		Dead = 8,
		Revive = 9,
		ReviveCountdown = 10,
		PausedRevive = 11,
		ReviveAd = 12,
		EndRun = 13
	}
}
