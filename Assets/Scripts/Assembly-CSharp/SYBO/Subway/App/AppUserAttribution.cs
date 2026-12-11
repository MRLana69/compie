using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Firebase.Messaging;
using SYBO.Core.Logging;

namespace SYBO.Subway.App
{
	public class AppUserAttribution
	{
		private const string PlayerPrefsDidRegister = "did_register";

		private const string FirebaseStatusDisabledEventName = "firebase_disabled";

		private const string FirebaseStatusParamName = "status";

		private const string SingularPassThroughKey = "_p";

		private Log _logger;

		private Dictionary<string, string> _attributionData;

		[CompilerGenerated]
		private Action m_OnAttributionReceived;

		public event Action OnAttributionReceived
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

		private void OnTokenReceived(object sender, TokenReceivedEventArgs token)
		{
		}

		private void OnNetworkChanged(bool status)
		{
		}

		private void TryToInitialize()
		{
		}

		public bool CanOpenUrl(string schema)
		{
			return false;
		}

		public Task<bool> OpenUrl(string schema)
		{
			return null;
		}

		public void SetUserConsent(bool consent)
		{
		}

		public void FakeTrigger(Dictionary<string, string> data)
		{
		}

		private void ClearAttributionData()
		{
		}

		private void OnUserAttributionDataReceived(Dictionary<string, string> data)
		{
		}

		public void RegisterToAttributionReceived(Action callback)
		{
		}

		public bool HasAttribution(string key)
		{
			return false;
		}

		public void ClearAttribution(string key)
		{
		}

		public bool TryGetAttribution<T>(string key, out T value)
		{
			value = default;
			return false;
		}
	}
}
