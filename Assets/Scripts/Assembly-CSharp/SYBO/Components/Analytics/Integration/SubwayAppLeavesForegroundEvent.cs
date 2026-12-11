using System;

namespace SYBO.Components.Analytics.Integration
{
	public class SubwayAppLeavesForegroundEvent : SubwayBaseSessionEvent
	{
		public override string EventName => null;

		public SubwayAppLeavesForegroundEvent()
		{
		}

		public SubwayAppLeavesForegroundEvent(DateTime eventTime, int sessionDelta)
		{
		}
	}
}
