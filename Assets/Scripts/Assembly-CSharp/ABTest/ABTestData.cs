using System.Collections.Generic;

namespace ABTest
{
	public class ABTestData
	{
		public class ABTestDataItem
		{
			public bool forceDisable;

			public string identifier;

			public string defaultPayload;

			public TestRange testRange;

			public string debugTitle;

			public List<string> debugPayload;
		}

		public const string ABTEST_SLOWER_REVIVE_TIMER = "slowrevivetimer";

		public const string ABTEST_INFINITE_REVIVE = "infiniterevive";

		public const string ABTEST_STORE_PRICE_TIER = "storepricetier";

		public static readonly List<ABTestDataItem> testData;
	}
}
