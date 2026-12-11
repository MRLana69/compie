using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Subway.Level
{
	public abstract class RandomizerHold : Selector
	{
		[SerializeField]
		private GameObject[] children;

		private int _currentRandomizedSectionIndex;

		private GameObject _lastSelectedObject;

		protected override void Initialize()
		{
		}

		public override void PerformSelection(List<GameObject> objectsToVisit)
		{
		}
	}
}
