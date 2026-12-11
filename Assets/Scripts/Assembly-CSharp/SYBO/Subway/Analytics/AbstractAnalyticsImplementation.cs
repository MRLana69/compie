using System.Threading.Tasks;
using SYBO.Ads.Data;
using SYBO.Core.Storage;

namespace SYBO.Subway.Analytics
{
	public abstract class AbstractAnalyticsImplementation
	{
		private const string LegacySampledValueKey = "sampledValueKey";

		private const string LegacyDidSampleRun = "didSampleRun";

		private const string LegacyIapConvertedKey = "IapConverted";

		private const string SampleDataFile = "sample_data.json";

		private FileStorage _storage;

		private AnalyticsSampleConfiguration _sampleConfiguration;

		protected bool _isEnabled;

		private AnalyticsIdentifiers _analyticsIdentifiers;

		private int _sampleValue;

		private TaskCompletionSource<string> _idfaCompletionTask;

		public bool IsEnabled => false;

		public AnalyticsIdentifiers GetIdentifiers()
		{
			return null;
		}

		public void SetSampleValue(int sampleValue)
		{
		}

		public void Initialize()
		{
		}

		public void Configure(bool enabled, int sampledValue, bool iapConverted)
		{
		}

		public abstract void SetExperimentProperties(string experiment, string variant);

		protected abstract void OnSetIDFA(string vendorIdentifier);

		protected abstract void OnSetIDFV(string vendorIdentifier);

		protected abstract void SetSampledProperty(int sampledVal);

		protected abstract void SetIAPConvertedProperty(bool converted);

		public void LogEvent(AnalyticsDataEvent evt, bool force = false)
		{
		}

		protected abstract void LogEventInternal(AnalyticsDataEvent evt);

		public void EnableCollection(bool value)
		{
		}

		protected abstract void OnEnableCollection(bool value);

		private void SetIapConverted(bool converted)
		{
		}

		private bool IsSampled(int sampleValue)
		{
			return false;
		}

		public bool IsIAPConverted()
		{
			return false;
		}

		public int GetSample()
		{
			return 0;
		}

		private void SetSample(int sampledValue)
		{
		}

		private void SaveSample()
		{
		}

		public void ClearSample()
		{
		}

		public Task RequestIDFA(AdUserData userData)
		{
			return null;
		}

		private void OnIDFARequestResponse(string advertisingId, bool trackingEnabled, string error)
		{
		}
	}
}
