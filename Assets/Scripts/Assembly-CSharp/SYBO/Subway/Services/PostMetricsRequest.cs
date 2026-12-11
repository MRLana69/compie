using System;
using System.Collections.Generic;
using SYBO.Subway.Meta;

namespace SYBO.Subway.Services
{
	[Serializable]
	public class PostMetricsRequest
	{
		public Dictionary<Metric, MetricData> metrics;

		public void AddMetric(Metric metric, long value)
		{
		}
	}
}
