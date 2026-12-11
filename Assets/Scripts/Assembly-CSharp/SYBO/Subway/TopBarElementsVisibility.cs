using System;

namespace SYBO.Subway
{
	[Flags]
	public enum TopBarElementsVisibility
	{
		ShowSettings = 1,
		ShowCurrencies = 2,
		ShowEventCoins = 4,
		ShowMultiplier = 8
	}
}
