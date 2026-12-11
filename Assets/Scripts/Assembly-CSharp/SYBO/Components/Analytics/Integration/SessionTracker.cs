namespace SYBO.Components.Analytics.Integration
{
	public class SessionTracker
	{
		private int _sessionTimeoutSeconds;

		private long _msTicksWhenLastActive;

		public SessionTracker(int sessionTimeoutSeconds)
		{
		}

		public void RegisterLastActiveMsTicks()
		{
		}

		public long GetMSTicksSinceLastActive()
		{
			return 0L;
		}

		public bool ShouldStartNewSession()
		{
			return false;
		}

		public bool ShouldStartNewSession(long msTicksSinceLastActive)
		{
			return false;
		}
	}
}
