using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace SYBO.Common.Benchmarking
{
	public class TemperatureMetric : BenchmarkMetric<float>
	{
		public class TemperatureStats
		{
			public float minTemperature;

			public float maxTemperature;

			public float totalSumOfAllTemperatures { get; private set; }

			public StringBuilder temperaturesArrayString { get; private set; }

			public void AddTemperature(float temperature)
			{
			}

			public float CalculateAverageTemperature(int temperatureCount)
			{
				return 0f;
			}
		}

		private static readonly RuntimePlatform[] SUPPORTED_PLATFORMS;

		public override void Update(float unscaledDeltaTime)
		{
		}

		public override void Sample()
		{
		}

		public override List<string> Serialize()
		{
			return null;
		}

		private bool isSupported()
		{
			return false;
		}

		private TemperatureStats GetTemperatureStats()
		{
			return null;
		}
	}
}
