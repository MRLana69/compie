using System;
using UnityEngine;

namespace SYBO.Common.Utilities
{
	[Serializable]
	public class WeightedObject<T> : IWeighted where T : class
	{
		[SerializeField]
		private int _weight;

		[SerializeField]
		private T _object;

		public int Weight => 0;

		public T Object => null;

		public WeightedObject()
		{
		}

		public WeightedObject(T weightedObject, int weight)
		{
		}
	}
}
