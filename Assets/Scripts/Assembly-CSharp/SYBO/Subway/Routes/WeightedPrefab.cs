using System;
using UnityEngine;

namespace SYBO.Subway.Routes
{
	[Serializable]
	public class WeightedPrefab<T> where T : Component
	{
		[SerializeField]
		[HideInInspector]
		private string _name;

		public int Weight;

		public T Prefab;

		public WeightedPrefab()
		{
		}

		public WeightedPrefab(T prefab, int weight)
		{
		}
	}
}
