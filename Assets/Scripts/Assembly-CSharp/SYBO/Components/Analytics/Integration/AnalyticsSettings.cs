using System;
using UnityEngine;

namespace SYBO.Components.Analytics.Integration
{
	[Serializable]
	public class AnalyticsSettings
	{
		private const bool DebugDefaultEnabled = false;

		private const string DebugDefaultBaseURL = "https://subwaysurf.dev.bladesofbrim.com";

		private const string DebugDefaultApplicationID = "subwaysurf";

		private const string DebugDefaultUserAgentString = "subwaysurf/01.69.00";

		private const float DebugDefaultSamplingThreshold = 1f;

		private const float MaxLiveSamplingThreshold = 0.1f;

		public const bool DefaultEnabled = false;

		public const bool DefaultFlushEnabled = true;

		public const string DefaultBaseURL = null;

		public const float DefaultSamplingThreshold = 0f;

		public const int DefaultMaxGamesWithoutFlush = 10;

		public const int DefaultGamesInSessionBeforeFirstFlush = 1;

		public const int UndefinedMaxGamesWithoutFlush = -1;

		public const int UndefinedGamesInSessionBeforeFirstFlush = -1;

		public const bool DefaultOnlyValidatedPurchases = true;

		private const string DefaultApplicationID = "subwaysurf";

		private const string DefaultUserAgentString = null;

		private const string DefaultApiVersion = "4.0";

		private const float DefaultWebRequestTimeoutSeconds = 60f;

		private const int DefaultSessionTimeoutSeconds = 1800;

		private const int DefaultChunkSizeThresholdKB = 512;

		private const int DefaultChunkCountLimit = 4;

		private const int DefaultStorageLimitKB = 2048;

		private readonly byte[] DefaultKey;

		private const string DefaultFilename = "analytics.log";

		[SerializeField]
		public bool Enabled;

		[SerializeField]
		public bool FlushEnabled;

		public string BaseURL;

		[SerializeField]
		private float _samplingThreshold;

		public int MaxGamesWithoutFlush;

		public int GamesInSessionBeforeFirstFlush;

		public bool OnlyValidatedPurchases;

		public string ApplicationID;

		public string ApiVersion;

		public float WebRequestTimeoutSeconds;

		public int SessionTimeoutSeconds;

		public int ChunkSizeThresholdKB;

		public int StorageLimitKB;

		public byte[] Key;

		public string UserAgentString;

		public float SamplingThreshold
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public void SetDefaults()
		{
		}

		public void SetDebugDefaults()
		{
		}

		private void SetCommonDefaults()
		{
		}

		public void CopyFrom(AnalyticsSettings other)
		{
		}
	}
}
