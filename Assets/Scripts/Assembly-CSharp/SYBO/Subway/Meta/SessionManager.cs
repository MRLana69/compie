using System;

namespace SYBO.Subway.Meta
{
	public class SessionManager
	{
		private bool _onFocus;

		private bool _hasStarted;

		public SessionAdsWatcher AdsWatcher;

		public SessionViewWatcher ViewWatcher;

		public DateTime SessionStarted;

		public DateTime NextRestartDateTime;

		private double _timeUntilSessionRestart;

		public void Initialize()
		{
		}

		public void StartSession()
		{
		}

		public void Update()
		{
		}

		public void Clean()
		{
		}

		public void Debug_ForceEndSession()
		{
		}

		private void NotifySessionStarted()
		{
		}

		private void NotifySessionEnd()
		{
		}

		private void CalculateNextOutOfFocusReset()
		{
		}

		private void OnAppQuit()
		{
		}

		private void OnAppFocus(bool onFocus)
		{
		}
	}
}
