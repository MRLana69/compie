using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace SYBO.Common.Benchmarking
{
	public class InstantiatedObjectsMetric : BenchmarkMetric<int>
	{
		private int _instantiatedObjectsCount;

		private bool _reportObjectNames;

		private StringBuilder _instantiatedObjectsString;

		private List<string> _stringEntries;

		public InstantiatedObjectsMetric(bool reportObjectNames = false)
		{
		}

		public override void Initialize(int initialSampleCount)
		{
		}

		public override void Cleanup()
		{
		}

		private void PoolManager_OnObjectInstantiated(Transform transform)
		{
		}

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
	}
}
