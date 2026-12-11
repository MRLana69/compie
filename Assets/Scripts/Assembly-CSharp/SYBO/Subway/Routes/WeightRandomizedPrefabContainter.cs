using System;
using System.Collections;
using System.Collections.Generic;
using SYBO.Common.Utilities;
using UnityEngine;

namespace SYBO.Subway.Routes
{
	[Serializable]
	public class WeightRandomizedPrefabContainter<TWeighted, T> : IEnumerable<TWeighted>, IEnumerable where TWeighted : WeightedPrefab<T> where T : Component
	{
		[SerializeField]
		private List<TWeighted> _weightedPrefabs;

		private WeightRandomizedContainer<T> _weightedRandomizedPrefabs;

		private SemiRandomlyOrderedList<T> _randomlyOrderedPrefabs;

		private Func<T, bool> _pickEvaluator;

		public bool IsEmpty => false;

		public string Name { get; set; }

		public int Count => 0;

		// C# has no syntax for parameterized property 'Item'.
		public TWeighted get_Item(int index)
		{
			return null;
		}

		public void set_Item(int index, TWeighted value)
		{
		}

		public int GetTotalWeight()
		{
			return 0;
		}

		public IEnumerator<TWeighted> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		private IEnumerator<TWeighted> PrefabIterator()
		{
			return null;
		}

		public void Add(TWeighted item)
		{
		}

		public bool Contains(TWeighted item)
		{
			return false;
		}

		public bool Contains(T item)
		{
			return false;
		}

		public void Clear()
		{
		}

		public void RemoveEmptyEntries()
		{
		}

		public void SetPickEvaluator(Func<T, bool> evaluator)
		{
		}

		private void BuildRandomlyOrderedPrefabList(SyboRandom random)
		{
		}

		public T PickSemiRandomlyOrderedPrefab(SyboRandom random)
		{
			return null;
		}

		public T PickRandomPrefab(SyboRandom random)
		{
			return null;
		}

		public override string ToString()
		{
			return null;
		}
	}
}
