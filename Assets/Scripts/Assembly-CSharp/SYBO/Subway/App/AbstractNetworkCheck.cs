using System;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using SYBO.Core.Logging;
using SYBO.Network.Connection;

namespace SYBO.Subway.App
{
	public abstract class AbstractNetworkCheck
	{
		[CompilerGenerated]
		private Action<bool> m_OnChanged;

		public abstract bool IsAvailable { get; }

		public abstract bool WasEverAvailable { get; }

		public abstract NetworkStatus CurrentNetworkStatus { get; }

		public abstract DateTime ServerTime { get; }

		public abstract bool HasServerTime { get; }

		public event Action<bool> OnChanged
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

		public abstract void Initialize(HttpClient httpClient, Log log);

		public abstract Task<bool> ScheduleInternetConnectionCheck();

		protected void NotifyChange(bool value)
		{
		}
	}
}
