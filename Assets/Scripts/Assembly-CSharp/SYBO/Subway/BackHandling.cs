using System;

namespace SYBO.Subway
{
	[Serializable]
	public enum BackHandling
	{
		None = 0,
		FirePauseEvent = 1,
		QuitApplication = 2,
		FireAndroidBackEvent = 3
	}
}
