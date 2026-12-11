using System.Collections.Generic;
using UnityEngine;

namespace ABTest
{
	public class ABTest
	{
		private const string ONLINESETTINGS_ABTEST_PREFIX = "abtest";

		private const string ONLINESETTINGS_ABTEST_VERSION_KEY = "version";

		private const string ONLINESETTINGS_ABTEST_DEFAULT_PAYLOAD_KEY = "default_payload_override";

		private const string ONLINESETTINGS_ABTEST_ACTIVE_KEY = "active";

		private const string ONLINESETTINGS_ABTEST_MIN_INSTALL_DATETIME_KEY = "min_install_datetime";

		private const string ONLINESETTINGS_ABTEST_MAX_INSTALL_DATETIME_KEY = "max_install_datetime";

		private const string ONLINESETTINGS_ABTEST_EXCLUDED_TAGS_KEY = "excluded_tags";

		private const string ONLINESETTINGS_ABTEST_SEGMENT_OFFSET_KEY = "segment_offset";

		private const string ONLINESETTINGS_ABTEST_SEGMENT_SIZE_KEY = "segment_size";

		private const string ONLINESETTINGS_ABTEST_SEGMENT_PAYLOAD_KEY = "segment_payload";

		private const string ONLINESETTINGS_ABTEST_TAG_KEY = "tag";

		private const string ONLINESETTINGS_ABTEST_INCLUDE_ANALYTICS_SAMPLING_RANGE_KEY = "include_analytics_sampling_key_range";

		private const string ONLINESETTINGS_ABTEST_EXCLUDE_ANALYTICS_SAMPLING_RANGE_KEY = "exclude_analytics_sampling_key_range";

		private const string ONLINESETTINGS_ABTEST_DEBUG_ENABLE_ANALYTICS_SAMPLING_KEY_CHECK = "debug_enable_analytics_sampling_key_range";

		private const int DEFAULT_ABTEST_VERSION = 0;

		private const bool DEFAULT_ABTEST_ACTIVE = false;

		private const bool DEFAULT_ABTEST_DEBUG_ENABLE_ANALYTICS_SAMPLING_KEY_CHECK = false;

		private const string DEFAULT_ABTEST_DEFAULT = "";

		private const string DEFAULT_ABTEST_MIN_INSTALL_DATETIME = "";

		private const string DEFAULT_ABTEST_MAX_INSTALL_DATETIME = "";

		private const string DEFAULT_ABTEST_EXCLUDED_TAGS = "";

		private const string DEFAULT_ABTEST_SEGMENT_OFFSET = "";

		private const string DEFAULT_ABTEST_SEGMENT_SIZE = "";

		private const string DEFAULT_ABTEST_SEGMENT_PAYLOAD = "";

		private const string DEFAULT_ABTEST_INCLUDE_ANALYTICS_SAMPLING_RANGE = "";

		private const string DEFAULT_ABTEST_EXCLUDE_ANALYTICS_SAMPLING_RANGE = "";

		private const string DEBUG_PAYLOAD_PREFIX = "debug_payload_";

		private static readonly FloatRange[] KILOO_ANALYTICS_SAMPLING_KEY_TEST_RANGES;

		private static readonly FloatRange[] SYBO_ANALYTICS_SAMPLING_KEY_TEST_RANGES;

		private readonly string _identifier;

		private readonly float _sample;

		private readonly TestRange _analyticsSamplingKeyRange;

		private readonly float _analyticsSamplingKey;

		private int _version;

		private int _segmentIndex;

		public int segmentIndex => 0;

		public bool isForcedDisabled { get; private set; }

		public bool isActive { get; private set; }

		public string payload { get; private set; }

		public string defaultPayload { get; private set; }

		public string tag { get; private set; }

		public ABTest(ABTestData.ABTestDataItem testDataItem)
		{
		}

		public void Update(List<string> tags)
		{
		}

		private bool IsExcludedByIncludeAnalyticsSamplingKeyRange()
		{
			return false;
		}

		private bool IsExcludedByExcludeAnalyticsSamplingKeyRange()
		{
			return false;
		}

		private bool IsExcludedByAnalyticsSamplingKeyTestRanges()
		{
			return false;
		}

		private bool IsCheckForAnalyticsSamplingKeyRangeEnabled()
		{
			return false;
		}

		private string RangesToText(IEnumerable<FloatRange> ranges)
		{
			return null;
		}

		private IEnumerable<FloatRange> GetAnalyticsSamplingKeyTestRanges()
		{
			return null;
		}

		public string GetPayload()
		{
			return null;
		}

		public bool GetPayload(bool defaultValue)
		{
			return false;
		}

		public uint GetPayload(uint defaultValue)
		{
			return 0u;
		}

		public int GetPayload(int defaultValue)
		{
			return 0;
		}

		private static string GetOnlineSettingsKey(string identifier, string key)
		{
			return null;
		}

		public FloatRange ParseKeyRange(string str, char separator)
		{
			return null;
		}

		private static List<float> ParseFloatList(string str, char separator)
		{
			return null;
		}

		public bool HasDebugPayload()
		{
			return false;
		}

		public string GetDebugPayload()
		{
			return null;
		}

		public void EnableDebugPayload(string value)
		{
		}

		public void DisableDebugPayload()
		{
		}

		private static void LogWarn(string msg, string identifier, Object context = null)
		{
		}

		private static void LogErr(string msg, string identifier, Object context = null)
		{
		}

		private static void Log(string msg, string identifier, Object context = null)
		{
		}
	}
}
