namespace SYBO.Subway.Analytics
{
	public class FirebaseAnalyticsImplementation : AbstractAnalyticsImplementation
	{
		private const string IDFA = "IDFA";

		private const string IDFV = "vendor_id";

		private const string Experiment = "experiment";

		private const string Variant = "variant";

		private const string SampledValue = "sampled_value";

		private const string IapConverted = "iap_converted";

		private const string DEFAULT_EXPERIMENT = "default";

		private const string DEFAULT_VARIANT = "default";

		public override void SetExperimentProperties(string experiment, string variant)
		{
		}

		protected override void OnSetIDFA(string advertisingId)
		{
		}

		protected override void OnSetIDFV(string vendorIdentifier)
		{
		}

		protected override void SetSampledProperty(int sampledVal)
		{
		}

		protected override void SetIAPConvertedProperty(bool converted)
		{
		}

		protected override void OnEnableCollection(bool value)
		{
		}

		protected override void LogEventInternal(AnalyticsDataEvent evt)
		{
		}
	}
}
