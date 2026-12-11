using SYBO.Common;

namespace SYBO.Subway.State
{
	public class RunStateReviveCountdown : RunStateCountdown
	{
		protected override EventChannel GetCountdownStartedEvent()
		{
			return null;
		}

		protected override int GetCountdownTime()
		{
			return 0;
		}
	}
}
