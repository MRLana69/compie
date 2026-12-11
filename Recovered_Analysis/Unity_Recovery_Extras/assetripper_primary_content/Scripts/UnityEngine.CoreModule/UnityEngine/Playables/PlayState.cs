using System;

namespace UnityEngine.Playables;

public enum PlayState
{
	Paused = 0,
	Playing = 1,
	[Obsolete]
	Delayed = 2
}
