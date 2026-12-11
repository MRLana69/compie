using System;
using UnityEngine;

namespace SYBO.Subway
{
	[Serializable]
	public class WeightedChild : IWeightedElement
	{
		public GameObject GameObject;

		public int Weight;

		int IWeightedElement.Weight => 0;
	}
}
