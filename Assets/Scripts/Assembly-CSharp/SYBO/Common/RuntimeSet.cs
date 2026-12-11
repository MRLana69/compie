using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Common
{
	public abstract class RuntimeSet<T> : ScriptableObject
	{
		private List<T> _elements;

		public int Count => 0;

		public IEnumerable<T> Elements => null;

		public void Add(T element)
		{
		}

		public void Remove(T element)
		{
		}
	}
}
