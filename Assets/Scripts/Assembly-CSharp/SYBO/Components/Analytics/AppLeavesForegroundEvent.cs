using System;

namespace SYBO.Components.Analytics
{
	public class AppLeavesForegroundEvent : BaseSessionEvent
	{
		public override string EventName => null;

		public AppLeavesForegroundEvent()
		{
		}

		public AppLeavesForegroundEvent(DateTime eventTime, int sessionDelta)
		{
		}
	}
}
