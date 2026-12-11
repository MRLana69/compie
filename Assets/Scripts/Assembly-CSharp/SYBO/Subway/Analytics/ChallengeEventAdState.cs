using System;

namespace SYBO.Subway.Analytics
{
	[Flags]
	public enum ChallengeEventAdState
	{
		None = 0,
		Offered = 1,
		Required = 2,
		Watched = 4
	}
}
