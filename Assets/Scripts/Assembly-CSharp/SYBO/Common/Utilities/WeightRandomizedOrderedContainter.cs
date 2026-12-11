using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Common.Utilities
{
	[Serializable]
	public class WeightRandomizedOrderedContainter<TWeighted, T> : IEnumerable<TWeighted>, IEnumerable where TWeighted : WeightedObject<T> where T : class
	{
		[SerializeField]
		private List<TWeighted> _weightedObjects;

		private WeightRandomizedContainer<T> _weightedRandomizedObjects;

		private SemiRandomlyOrderedList<T> _randomlyOrderedObjects;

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

		public IEnumerator<TWeighted> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		private IEnumerator<TWeighted> Enumerator()
		{
			return null;
		}

		public void Add(TWeighted item)
		{
		}

		public void Clear()
		{
		}

		public TWeighted Find(Predicate<TWeighted> predicate)
		{
			return null;
		}

		public void SetPickEvaluator(Func<T, bool> evaluator)
		{
		}

		private void BuildRandomlyOrderedList(SyboRandom random)
		{
		}

		public T PickSemiRandomlyOrdered(SyboRandom random)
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
