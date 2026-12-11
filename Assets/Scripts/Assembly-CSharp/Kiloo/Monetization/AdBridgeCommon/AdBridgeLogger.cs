using UnityEngine;

namespace Kiloo.Monetization.AdBridgeCommon
{
	public class AdBridgeLogger
	{
		private string _platform;

		private string _providerId;

		private AdBridgeMethodInvoker _defaultAdBridgeMethodInvoker;

		private bool _isLoggingEnabled;

		public AdBridgeLogger(string providerId, bool isLoggingEnabled, AdBridgeMethodInvoker defaultAdBridgeMethodInvoker)
		{
		}

		public void UpdateDebugLogsState()
		{
		}

		public void LogError(string msg, Object context = null)
		{
		}

		public void LogWarning(string msg, Object context = null)
		{
		}

		public void Log(string msg, Object context = null)
		{
		}
	}
}
