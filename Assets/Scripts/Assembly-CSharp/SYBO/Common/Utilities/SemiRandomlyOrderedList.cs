using System;
using System.Collections.Generic;

namespace SYBO.Common.Utilities
{
	public class SemiRandomlyOrderedList<T>
	{
		private List<T> _readyEntries;

		private List<T> _usedEntries;

		private List<T> _allEntries;

		private HashSet<T> _evaluatedEntries;

		public bool IsEmpty => false;

		public int TotalEntries => 0;

		public List<T> ReadyEntries => null;

		public List<T> UsedEntries => null;

		public List<T> AllEntries => null;

		public void Build(IEnumerable<T> sourceList, SyboRandom random)
		{
		}

		public void Add(T entry)
		{
		}

		public void Clear()
		{
		}

		public void Reset(SyboRandom random)
		{
		}

		public T GetNext(SyboRandom random)
		{
			return default;
		}

		public T GetNextMatching(SyboRandom random, Func<T, bool> matchSelector)
		{
			return default;
		}

		public void Consume(T entry, SyboRandom random)
		{
		}

		private void RegenerateIfNeeded(SyboRandom random)
		{
		}

		private void Regenerate(SyboRandom random)
		{
		}

		public static void TestUniformity()
		{
		}
	}
}
