using System;
using System.Collections.Generic;
using SYBO.Subway.Meta;

namespace SYBO.Subway.Services
{
	[Serializable]
	public class FriendMetrics
	{
		public string uid;

		public Dictionary<Metric, MetricData> entries;

		public long TryGetMetric(Metric metric)
		{
			return 0L;
		}
	}
}
