using System.Collections.Generic;

namespace SYBO.Common.Utilities
{
	public class WeightRandomizedContainer<T> where T : class
	{
		private class WeightedEntry
		{
			public int AccumulatedWeight;

			public T WeightedObject;

			public WeightedEntry(T weightedObject, int accumulatedWeight)
			{
			}
		}

		private List<WeightedEntry> _entries;

		private int _accumulatedWeight;

		public bool IsEmpty => false;

		public int Count => 0;

		public void Clear()
		{
		}

		public void Add(T prefab, int weight)
		{
		}

		public T GetRandom(SyboRandom random)
		{
			return null;
		}
	}
}
