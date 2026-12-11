using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using SYBO.Ads.Data;

namespace SYBO.Subway.Analytics
{
	public class AnalyticsManager
	{
		[CompilerGenerated]
		private Action<AnalyticsDataEvent> m_OnEvent;

		private AbstractAnalyticsImplementation _implementation;

		private CancellationTokenSource _cancellationToken;

		public bool IsEnabled => false;

		public event Action<AnalyticsDataEvent> OnEvent
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public Task Initialize()
		{
			return null;
		}

		public Task RequestAdvertisingId(AdUserData userData)
		{
			return null;
		}

		private void OnNetworkChanged(bool status)
		{
		}

		private Task TryToInitialize(CancellationToken token)
		{
			return null;
		}

		public void LogEvent(AnalyticsDataEvent evt)
		{
		}

		public void LogEvent(AnalyticsDataEvent evt, bool force)
		{
		}

		public void Configure(bool enabled, int sampledValue, bool iapConverted)
		{
		}

		public int GetSample()
		{
			return 0;
		}

		public bool GetIapConverted()
		{
			return false;
		}

		public AnalyticsIdentifiers GetIdentifiers()
		{
			return null;
		}

		public void SetExperimentProperties(string experiment, string variant)
		{
		}

		public void ClearSample()
		{
		}
	}
}
